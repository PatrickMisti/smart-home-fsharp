module Api.Program

open System
open Akka.FSharp
open Akka.Hosting
open Akka.Logger.Serilog
open Akka.Persistence.Sql.Hosting
open Fable.Remoting.Giraffe
open Fable.Remoting.Server
open Giraffe
open Microsoft.AspNetCore.Builder
open Microsoft.AspNetCore.Http
open Microsoft.Extensions.DependencyInjection
open Microsoft.Extensions.Hosting
open Serilog
open Shared
open Api.ActorSystem
open Microsoft.Extensions.Configuration
open Akka.Remote.Hosting
open Akka.Cluster.Hosting
open Akka.Cluster.Sharding
open Api.ActorSystem.Cluster
open Akka.Cluster.Tools.PublishSubscribe
open Akka.Actor
open Google.Protobuf
open Api.Publisher

[<Literal>]
let exitCode = 0

let remotingHandler: HttpHandler =
    Remoting.createApi ()
    |> Remoting.withRouteBuilder Route.builder
    |> Remoting.fromContext (fun (ctx: HttpContext) ->
        let registry = ctx.GetService<ActorRegistry>()
        SmartHomeApi.create (registry.Get<ClusterSharding.DeviceShardingKey>()) (registry.Get<Dispatcher.DispatcherKey>()))
    |> Remoting.buildHttpHandler

let webApp: HttpHandler =
    choose [
        remotingHandler
        GET >=> route "/api/device-stream" >=> DeviceStream.handler
        GET >=> route "/health" >=> text "ok"
        RequestErrors.NOT_FOUND "Not found"
    ]

let configureAkka (cluster: ClusterOptions.ClusterSettings) (persistence: Persistence.PersistenceOptions) (akka: AkkaConfigurationBuilder) (_: IServiceProvider) =
    akka
        .WithRemoting(cluster.Remote.Host, cluster.Remote.Port)
        .WithClustering(ClusterOptions(SeedNodes = cluster.ClusterSeeds))
        .WithDistributedPubSub(cluster.PubSub)
        .WithShardRegion<ClusterSharding.DeviceShardingKey>(
            typeName = "device",
            entityPropsFactory = (fun _ registry ->
                    let mediator = registry.Get<DistributedPubSub>()
                    System.Func<string,Props>(fun id -> ClusterSharding.buildDeviceSchema mediator id)
                    ), 
            messageExtractor = ClusterSharding.buildExtractor,
            shardOptions = ClusterSharding.deviceShardOptions
        )
        .WithShardRegion<ClusterSharding.RuleShardingKey>(
            typeName = "rule",
            entityPropsFactory = (fun _ registry ->
                    let mediator = registry.Get<DistributedPubSub>()
                    System.Func<string, Props>(fun id -> ClusterSharding.buildRuleSchema mediator id)
                    ),
            messageExtractor = ClusterSharding.buildExtractor,
            shardOptions = ShardOptions()
        )
        .ConfigureLoggers(fun loggers -> loggers.AddLogger<SerilogLogger>() |> ignore)
        .WithSqlPersistence(
            connectionString = persistence.ConnectionString,
            providerName = persistence.Provider,
            autoInitialize = true
        )
        .WithActors(
            fun sys registry resolver -> 
                let config = resolver.GetService<IConfiguration>()
                let sharding = registry.Get<ClusterSharding.DeviceShardingKey>()
                let overview = spawn sys "device-overview" (DeviceOverviewActor.create (registry.Get<DistributedPubSub>()))
                registry.Register<DeviceOverviewActor.DeviceOverviewKey>(overview)
                let disp = spawn sys "dispatcher" (Dispatcher.create config sharding)
                registry.Register<Dispatcher.DispatcherKey>(disp)
        )
    |> ignore

[<EntryPoint>]
let main args =
    let builder = WebApplication.CreateBuilder(args)

    builder.Host.UseSerilog(fun context _ logging -> logging.ReadFrom.Configuration(context.Configuration) |> ignore)
    |> ignore

    let persistence = Persistence.load builder.Configuration
    let cluster = ClusterOptions.loadConfig builder.Configuration

    builder.Services.AddGiraffe() |> ignore
    builder.Services.AddAkka("smart-home", configureAkka cluster persistence) |> ignore
    // builder.Services.AddHostedService<ZigbeeService.ZigbeeService>() |> ignore

    let app = builder.Build()
    app.UseGiraffe webApp
    app.Run()

    exitCode

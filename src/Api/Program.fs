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
open Microsoft.Extensions.DependencyInjection
open Microsoft.Extensions.Hosting
open Serilog
open Shared
open Api.ActorSystem
open Microsoft.Extensions.Configuration

[<Literal>]
let exitCode = 0

let remotingHandler: HttpHandler =
    Remoting.createApi ()
    |> Remoting.withRouteBuilder Route.builder
    |> Remoting.fromValue (SmartHomeApi.create ())
    |> Remoting.buildHttpHandler

let webApp: HttpHandler =
    choose [
        remotingHandler
        GET >=> route "/health" >=> text "ok"
        RequestErrors.NOT_FOUND "Not found"
    ]

let configureAkka (persistence: Persistence.PersistenceOptions) (akka: AkkaConfigurationBuilder) (_: IServiceProvider) =
    akka
        .ConfigureLoggers(fun loggers -> loggers.AddLogger<SerilogLogger>() |> ignore)
        .WithSqlPersistence(
            connectionString = persistence.ConnectionString,
            providerName = persistence.Provider,
            autoInitialize = true
        )
        .WithActors(
            fun sys registry resolver -> 
                let address = resolver.GetService<IConfiguration>()
                let disp = spawn sys "dispatcher" (Dispatcher.createDispatcher address)
                registry.Register<Dispatcher.DispatcherKey>(disp)
        )
    |> ignore

[<EntryPoint>]
let main args =
    let builder = WebApplication.CreateBuilder(args)

    builder.Host.UseSerilog(fun context _ logging -> logging.ReadFrom.Configuration(context.Configuration) |> ignore)
    |> ignore

    let persistence = Persistence.load builder.Configuration

    builder.Services.AddGiraffe() |> ignore
    builder.Services.AddAkka("smart-home", configureAkka persistence) |> ignore
    // builder.Services.AddHostedService<ZigbeeService.ZigbeeService>() |> ignore

    let app = builder.Build()
    app.UseGiraffe webApp
    app.Run()

    exitCode

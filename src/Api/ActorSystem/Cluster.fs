namespace Api.ActorSystem.Cluster

open Serilog
open Microsoft.Extensions.Configuration
open Api.Builder.Utils
open Akka.FSharp
open Akka.Actor
open Api.ActorSystem
open Api.ActorSystem.ShardRegion
open Api.Builder.Messages
open Akka.Cluster.Sharding

module ClusterOptions = 
    let private log = Log.ForContext("ShardingContext", "ClusterSharding")

    [<Literal>]
    let private ConfigName = "ClusterConfig"

    [<CLIMutable>]
    type IpEndpoint = {
        Host: string
        Port: int
    }
    
    [<CLIMutable>]
    type ClusterSettings = {
        Remote: IpEndpoint
        ClusterSeeds: string array
        PubSub: string
    }

    let loadConfig (config: IConfiguration) : ClusterSettings =
        config |> ConfigUtils.loadFromAppsettings<ClusterSettings> ConfigName

module ClusterSharding =
    open ClusterOptions

    type ShardingKey = class end

    let private propsOf(behavior: Actor<'Msg> -> Cont<'Msg, 'R>) : Props =
        Props.Create(typeof<FunActor<'Msg, 'R>>, behavior)

    let buildSchema(mediator: IActorRef)(id: string) : Props = propsOf(DeviceActor.create id mediator)

    let private entityId(message: obj) : string | null =
        match message with
        | :? DeviceEnvelope as e -> e.DeviceId
        | _ -> null

    let private unwrap(message: obj) : obj =
        match message with
        | :? DeviceEnvelope as e -> e.Msg :> obj
        | other -> other

    let buildExtractor: IMessageExtractor =
        HashCodeMessageExtractor.Create(10, entityId, unwrap)


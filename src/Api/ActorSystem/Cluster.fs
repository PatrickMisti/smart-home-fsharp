namespace Api.ActorSystem.Cluster

open Serilog
open Microsoft.Extensions.Configuration
open Api.Builder.Utils
open Akka.FSharp
open Akka.Actor
open Api.ActorSystem
open Api.ActorSystem.ShardRegion
open Api.Builder.Messages
open Akka.Cluster.Hosting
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

    type DeviceShardingKey = class end
    type RuleShardingKey = class end

    // A stopped device actor loses its configuration and ignores states until the next device list.
    // Battery devices report rarely, so their actors have to survive long idle times.
    let deviceShardOptions: ShardOptions = ShardOptions(ShouldPassivateIdleEntities = false)

    let private propsOf(behavior: Actor<'Msg> -> Cont<'Msg, 'R>) : Props =
        Props.Create(typeof<FunActor<'Msg, 'R>>, behavior)

    let buildDeviceSchema(mediator: IActorRef) (id: string) : Props =
        propsOf(DeviceActor.create id mediator)

    let buildRuleSchema(mediator: IActorRef) (id: string) : Props =
        propsOf(RuleActor.create id mediator)

    let private entityId(message: obj) : string | null =
        match message with
        | :? DeviceEnvelope as e -> e.DeviceId
        | :? RuleEnvelope as r -> r.RuleId
        | _ -> null

    let private unwrap(message: obj) : obj =
        match message with
        | :? DeviceEnvelope as e -> e.Msg :> obj
        | :? RuleEnvelope as r -> r.Msg :> obj
        | other -> other

    let buildExtractor: IMessageExtractor =
        HashCodeMessageExtractor.Create(10, entityId, unwrap)


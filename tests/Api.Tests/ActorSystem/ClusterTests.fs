module Api.Tests.ActorSystem.ClusterTests

open Akka.TestKit.Xunit
open Xunit
open Api.ActorSystem.Cluster
open Api.Builder.Messages
open Api.Tests.ActorSystem

let private envelopeFor deviceId message = { DeviceId = deviceId; Msg = message }

[<Fact>]
let ``Entity id of an envelope is its device id`` () =
    let entityId = ClusterSharding.buildExtractor.EntityId(envelopeFor "kitchen-lamp" DeviceRegistered)

    Assert.Equal("kitchen-lamp", entityId)

[<Fact>]
let ``Message without envelope has no entity id`` () =
    Assert.Null(ClusterSharding.buildExtractor.EntityId "not an envelope")

[<Fact>]
let ``Device actor receives the message without its envelope`` () =
    let message = Device TestData.devices.Head

    let unwrapped = ClusterSharding.buildExtractor.EntityMessage(envelopeFor "kitchen-lamp" message)

    Assert.Equal(box message, unwrapped)

[<Fact>]
let ``Messages for the same device go to the same shard`` () =
    let shardOf (message: obj) = ClusterSharding.buildExtractor.ShardId message

    Assert.Equal(
        shardOf (envelopeFor "kitchen-lamp" DeviceRegistered),
        shardOf (envelopeFor "kitchen-lamp" (Device TestData.devices.Head)))

[<Fact>]
let ``Cluster settings are read from the ClusterConfig section`` () =
    let configuration =
        TestData.configurationOf
            [ "ClusterConfig:Remote:Host", "10.0.0.5"
              "ClusterConfig:Remote:Port", "4053"
              "ClusterConfig:ClusterSeeds:0", "akka.tcp://smart-home@10.0.0.5:4053" ]

    let settings = ClusterOptions.loadConfig configuration

    Assert.Equal("10.0.0.5", settings.Remote.Host)
    Assert.Equal(4053, settings.Remote.Port)
    Assert.Equal<string array>([| "akka.tcp://smart-home@10.0.0.5:4053" |], settings.ClusterSeeds)

[<Fact>]
let ``Idle device actors are not stopped`` () =
    Assert.False ClusterSharding.deviceShardOptions.ShouldPassivateIdleEntities

type DeviceEntityTests() =
    inherit TestKit()

    [<Fact>]
    member this.``Entity props create a device actor that confirms devices``() =
        let entity = this.Sys.ActorOf(ClusterSharding.buildDeviceSchema (this.CreateTestProbe().Ref) "kitchen-lamp")

        entity.Tell(Device TestData.devices.Head, this.TestActor)

        this.ExpectMsg DeviceRegistered |> ignore

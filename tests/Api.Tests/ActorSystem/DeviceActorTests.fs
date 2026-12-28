module Api.Tests.ActorSystem.DeviceActorTests

open System
open Akka.Cluster.Tools.PublishSubscribe
open Akka.FSharp
open Akka.TestKit.Xunit
open Xunit
open Api.ActorSystem.ShardRegion
open Api.ActorSystem.ShardRegion.DeviceActor
open Api.Builder.Messages
open Api.Builder.Utils
open Shared.Zigbee.Domain
open Api.Tests.ActorSystem

type DeviceActorTests() =
    inherit TestKit()

    [<Fact>]
    member this.``Device message is confirmed with DeviceRegistered``() =
        let device = spawn this.Sys "device" (create "kitchen-lamp" (this.CreateTestProbe().Ref))

        device.Tell(Device TestData.devices.Head, this.TestActor)

        this.ExpectMsg DeviceRegistered |> ignore

    [<Fact>]
    member this.``Messages other than Device get no reply``() =
        let device = spawn this.Sys "device" (create "kitchen-lamp" (this.CreateTestProbe().Ref))
        let otherSender = this.CreateTestProbe()

        device.Tell(DeviceRegistered, otherSender)
        device.Tell(Device TestData.devices.Head, this.TestActor)

        // The actor handles its mailbox in order, so once the Device reply is here
        // any reply to the first message would already be queued at otherSender.
        this.ExpectMsg DeviceRegistered |> ignore
        otherSender.ExpectNoMsg(System.TimeSpan.Zero)

    [<Fact>]
    member this.``Repeated Device message is confirmed and updates the configuration but keeps the state``() =
        let device = spawn this.Sys "device" (create "kitchen-lamp" (this.CreateTestProbe().Ref))
        let config = TestData.devices.Head
        let changedConfig = { config with Disabled = not config.Disabled }
        let state =
            { Values = Map [ "state", TextValue "ON" ]
              ReceivedAt = DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero)
              Availability = Option.None }
        device.Tell(Device config, this.TestActor)
        this.ExpectMsg DeviceRegistered |> ignore
        device.Tell(DeviceState state, this.TestActor)
        this.ExpectMsg Ack |> ignore

        device.Tell(Device changedConfig, this.TestActor)
        this.ExpectMsg DeviceRegistered |> ignore

        device.Tell(RequestCurrentDeviceAndState, this.TestActor)
        this.ExpectMsg(GetCurrentDeviceAndState(changedConfig, state)) |> ignore

    [<Fact>]
    member this.``Registration and merged state changes are published for all devices``() =
        let mediator = this.CreateTestProbe()
        let device = spawn this.Sys "device" (create "kitchen-lamp" mediator.Ref)
        let config = TestData.devices.Head
        let firstReport = DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero)
        let secondReport = firstReport.AddMinutes 1.0
        let nextOverviewMessage () =
            mediator.FishForMessage<Publish>(fun publish -> publish.Topic = Topics.allDeviceStates).Message

        device <! Device config
        Assert.Equal(box (GetCurrentDeviceAndState(config, defaultDeviceState)), nextOverviewMessage ())
        device <! DeviceState { Values = Map [ "power", NumberValue 5.0; "state", TextValue "ON" ]; ReceivedAt = firstReport; Availability = Option.None }
        nextOverviewMessage () |> ignore
        device <! Availability Offline
        nextOverviewMessage () |> ignore
        device <! DeviceState { Values = Map [ "brightness", NumberValue 42.0 ]; ReceivedAt = secondReport; Availability = Option.None }

        let merged =
            { Values = Map [ "power", NumberValue 5.0; "state", TextValue "ON"; "brightness", NumberValue 42.0 ]
              ReceivedAt = secondReport
              Availability = Some Offline }
        Assert.Equal(box (GetCurrentDeviceAndState(config, merged)), nextOverviewMessage ())

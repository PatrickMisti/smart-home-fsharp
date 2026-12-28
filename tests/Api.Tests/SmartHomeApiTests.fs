module Api.Tests.SmartHomeApiTests

open Akka.TestKit.Xunit
open Api.ActorSystem.ShardRegion
open Api.Builder.Messages
open Api.Publisher
open Api.Tests.ActorSystem
open Shared.Zigbee.Domain
open Xunit

let private stateExpose: Expose =
    { Meta =
        { Name = "state"
          Property = "state"
          Label = "State"
          Description = ""
          Category = Option.None
          Access = Access.ofFlags 5
          Endpoint = Option.None }
      Kind = FreeText }

type SmartHomeApiTests() =
    inherit TestKit()

    [<Fact>]
    member this.``Refresh asks the device to report its readable properties``() =
        task {
            let shard = this.CreateTestProbe()
            let dispatcher = this.CreateTestProbe()
            let device = { TestData.devices.Head with Exposes = [ stateExpose ] }
            let api = SmartHomeApi.create shard.Ref dispatcher.Ref

            let refresh = api.refreshDeviceState device.Address |> Async.StartAsTask

            shard.ExpectMsg { DeviceId = IeeeAddress.value device.Address; Msg = RequestCurrentDeviceAndState } |> ignore
            shard.Reply(GetCurrentDeviceAndState(device, defaultDeviceState))
            let topic = $"zigbee2mqtt/{FriendlyName.value device.FriendlyName}/get"
            dispatcher.ExpectMsg(PublishCommand(topic, """{"state":""}""")) |> ignore
            dispatcher.Reply(Result<unit, string>.Ok())

            let! result = refresh
            Assert.Equal(Ok(), result)
        }

    [<Fact>]
    member this.``Refresh of a device without readable properties fails without a command``() =
        task {
            let shard = this.CreateTestProbe()
            let dispatcher = this.CreateTestProbe()
            let device = { TestData.devices.Head with Exposes = [] }
            let api = SmartHomeApi.create shard.Ref dispatcher.Ref

            let refresh = api.refreshDeviceState device.Address |> Async.StartAsTask
            shard.ExpectMsg<DeviceEnvelope>() |> ignore
            shard.Reply(GetCurrentDeviceAndState(device, defaultDeviceState))

            let! result = refresh
            Assert.True result.IsError
            dispatcher.ExpectNoMsg System.TimeSpan.Zero
        }

module Api.Tests.ActorSystem.PipeBuilderTests

open Xunit
open Akka.FSharp
open Akka.Streams
open Akka.Streams.Dsl
open Akka.TestKit
open Akka.TestKit.Xunit
open Shared.Zigbee.Domain
open Api.Builder.Utils.GeneralUtils
open Api.Mqtt
open Api.Builder.Connectors
open Api.ActorSystem.Infrastructur
open Api.Builder.Messages
open Api.Tests.ActorSystem

type PipeBuilderTests() =
    inherit TestKit()

    member private this.RunDevicePipe(message: Message, shard: TestProbe) =
        PipeBuilder.buildPipeDevice
            (Source.Single message)
            this.TestActor
            shard.Ref
            (this.Sys.Materializer())

    [<Fact>]
    member this.``Every bridge device is sent to the shard region``() =
        task {
            let shard = this.CreateTestProbe()

            let completion = this.RunDevicePipe(TestData.bridgeDevicesMessage, shard)
            let envelopes = TestData.confirmDevices shard TestData.devices

            let! _ = completion
            Assert.Equal<Set<string>>(TestData.idsOf TestData.devices, envelopes |> List.map _.DeviceId |> Set.ofList)
            Assert.All(envelopes, fun envelope -> Assert.True(envelope.Msg.IsDevice))
        }

    [<Fact>]
    member this.``Discovered devices are reported with address and friendly name``() =
        let shard = this.CreateTestProbe()

        this.RunDevicePipe(TestData.bridgeDevicesMessage, shard) |> ignore

        let reported =
            match this.ExpectMsg<DispatcherMsg>() with
            | DevicesDiscovered devices -> devices
            | other -> failwith $"Unexpected message {other}"
        let expected = [ for device in TestData.devices -> { Id = device.Address; Friendly = device.FriendlyName } ]
        Assert.Equal<DeviceArc list>(expected, reported)
        TestData.confirmDevices shard TestData.devices |> ignore

    [<Fact>]
    member this.``Availability is sent as availability and not as device state``() =
        let shard = this.CreateTestProbe()
        let device = TestData.devices.Head
        let message =
            { Topic = $"zigbee2mqtt/{FriendlyName.value device.FriendlyName}/availability"
              Payload = """{ "state": "online" }""" }

        PipeBuilder.buildPipeState
            (Source.Single message)
            (fun name -> if name = device.FriendlyName then Some device.Address else Option.None)
            shard.Ref
            (this.Sys.Materializer())
        |> ignore

        shard.ExpectMsg { DeviceId = IeeeAddress.value device.Address; Msg = Availability Online } |> ignore
        shard.Reply Ack

    [<Fact>]
    member this.``Payload that is not a device list is skipped``() =
        task {
            let shard = this.CreateTestProbe()

            let! _ = this.RunDevicePipe({ TestData.bridgeDevicesMessage with Payload = """{ "state": "ON" }""" }, shard)

            // The stream has completed, so nothing can still be on its way to the shard.
            shard.ExpectNoMsg(System.TimeSpan.Zero)
            this.ExpectNoMsg(System.TimeSpan.Zero)
        }

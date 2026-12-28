module Api.Tests.DeviceStreamTests

open System
open Akka.Actor
open Akka.Streams
open Akka.Streams.Dsl
open Akka.TestKit.Xunit
open Api.Publisher
open Api.Builder.Messages
open Api.Tests.ActorSystem
open Fable.Remoting.Json
open Newtonsoft.Json
open Shared.Zigbee.Domain
open Xunit

let private change: Device * DeviceState =
    TestData.devices.Head,
    { Values = Map [ "state", TextValue "ON"; "brightness", NumberValue 42.0 ]
      ReceivedAt = DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero)
      Availability = Some Online }

[<Fact>]
let ``Server sent event contains the change in the remoting format`` () =
    let event = DeviceStream.toServerSentEvent change

    Assert.StartsWith("data: ", event)
    Assert.EndsWith("\n\n", event)

    let json = event["data: ".Length ..].TrimEnd()
    Assert.DoesNotContain("\n", json)
    Assert.Equal(change, JsonConvert.DeserializeObject<Device * DeviceState>(json, FableJsonConverter()))

type DeviceStreamSourceTests() =
    inherit TestKit()

    [<Fact>]
    member this.``Source subscribes to the device overview and emits its devices``() =
        let overview = this.CreateTestProbe()
        let consumer = this.CreateTestProbe()

        (DeviceStream.source overview.Ref)
            .RunWith(Sink.ForEach(fun item -> consumer.Ref.Tell(item, ActorRefs.NoSender)), this.Sys.Materializer())
        |> ignore

        let (SubscribeDevices subscriber) = overview.ExpectMsg<DeviceOverviewMsg>()
        subscriber.Tell(GetCurrentDevice(fst change), ActorRefs.NoSender)
        subscriber.Tell(GetCurrentDeviceAndState change, ActorRefs.NoSender)

        consumer.ExpectMsg change |> ignore

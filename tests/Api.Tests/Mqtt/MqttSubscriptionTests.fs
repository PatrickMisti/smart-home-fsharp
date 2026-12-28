module Api.Tests.Mqtt.MqttSubscriptionTests

open System
open Akka.Streams
open Akka.Streams.Dsl
open Akka.TestKit.Xunit
open Api.Builder.Connectors
open Api.Mqtt
open Api.Tests.Mock
open Xunit

[<Literal>]
let private DevicesTopic = "zigbee2mqtt/bridge/devices"

[<Literal>]
let private LampTopic = "zigbee2mqtt/lamp"

type MqttSubscriptionTests() =
    inherit TestKit()

    member private this.FirstMessage(topicFilter: string, onSubscribe: FakeMqttClient.MqttClientProxy -> unit) =
        (MqttConnector.subscribe (FakeMqttClient.create onSubscribe) topicFilter)
            .RunWith(Sink.First<Message>(), this.Sys.Materializer())
            .WaitAsync(this.TestKitSettings.DefaultTimeout, TestContext.Current.CancellationToken)

    [<Fact>]
    member this.``Retained message sent during the subscription is received``() =
        task {
            let! message = this.FirstMessage(DevicesTopic, _.Deliver(DevicesTopic, "[]"))

            Assert.Equal({ Topic = DevicesTopic; Payload = "[]" }, message)
        }

    [<Fact>]
    member this.``Messages of other topics are skipped``() =
        task {
            let! message =
                this.FirstMessage(DevicesTopic, fun client ->
                    client.Deliver(LampTopic, "{}")
                    client.Deliver(DevicesTopic, "[]"))

            Assert.Equal(DevicesTopic, message.Topic)
        }

    [<Fact>]
    member this.``Wildcard subscription receives matching topics``() =
        task {
            let! message = this.FirstMessage("zigbee2mqtt/#", _.Deliver(LampTopic, "{}"))

            Assert.Equal(LampTopic, message.Topic)
        }

    [<Fact>]
    member this.``Failed subscription fails the stream``() =
        task {
            let! error =
                Assert.ThrowsAnyAsync<Exception>(fun () ->
                    this.FirstMessage(DevicesTopic, fun _ -> failwith "broker refused"))

            Assert.Contains("broker refused", error.ToString())
        }

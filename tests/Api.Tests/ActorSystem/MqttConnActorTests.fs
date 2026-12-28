module Api.Tests.ActorSystem.MqttConnActorTests

open Akka
open Akka.FSharp
open Akka.Streams
open Akka.Streams.Dsl
open Akka.TestKit.Xunit
open Xunit
open Api.Builder.Connectors
open Api.Builder.Messages
open Api.ActorSystem.Infrastructur.MqttConnActor
open Api.Tests.ActorSystem

type MqttConnActorTests() =
    inherit TestKit()

    [<Fact>]
    member this.``Publish is confirmed to the sender``() =
        let mqtt = spawn this.Sys "mqtt" (create TestData.stubMqttAddress)

        mqtt.Tell(Publish("zigbee2mqtt/lamp/get", "{}"), this.TestActor)

        Assert.Equal(Ok(), this.ExpectMsg<Result<unit, string>>())

    [<Fact>]
    member this.``Subscribe replies with a source of the topic messages``() =
        task {
            let mqtt = spawn this.Sys "mqtt" (create TestData.stubMqttAddress)

            mqtt.Tell(Subscribe TestData.stubBridgeDevicesMessage.Topic, this.TestActor)

            let source = this.ExpectMsg<Source<Message, NotUsed>>()
            let! messages = source.RunWith(Sink.Seq<Message>(), this.Sys.Materializer())
            Assert.Equal<Message seq>([ TestData.stubBridgeDevicesMessage ], messages)
        }

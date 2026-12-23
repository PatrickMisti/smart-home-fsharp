/// Manual checks against a real MQTT broker. They are explicit, so a plain `dotnet test` skips them.
/// Run them with: dotnet test --project tests/Api.Tests -- --explicit only
/// Broker address comes from MQTT_HOST and MQTT_PORT (default localhost:1883).
module Api.Tests.MqttConnectorTests

open System
open System.Text.Json
open Akka
open Akka.Actor
open Akka.Streams
open Akka.Streams.Dsl
open Xunit
open Api.Mqtt
open Api.Builder.Connectors

let private host = Environment.GetEnvironmentVariable "MQTT_HOST" |> Option.ofObj |> Option.defaultValue "rasp5"

let private port =
    Environment.GetEnvironmentVariable "MQTT_PORT" |> Option.ofObj |> Option.map int |> Option.defaultValue 1883

let private receiveTimeout = TimeSpan.FromSeconds 5.0

/// A unique topic outside zigbee2mqtt/ so the checks never switch real devices.
let private testTopic name = $"zigbee2mqtt/bridge/{name}"

/// Materializes the source right away, so the subscriber is listening before anything is published.
let private firstMessage (system: ActorSystem) (messages: Source<Message, NotUsed>) =
    messages
        .RunWith(Sink.First<Message>(), system.Materializer())
        .WaitAsync(receiveTimeout, TestContext.Current.CancellationToken)

[<Fact(Explicit = true)>]
let ``Published message reaches subscriber of the same topic`` () =
    task {
        use system = ActorSystem.Create "mqtt-connector-tests"
        let! connection = MqttConnector.connect host port TestContext.Current.CancellationToken
        let topic = testTopic "roundtrip"
        let! messages = connection.Subscribe topic
        let message = firstMessage system messages

        do! connection.Publish topic "hello"

        let! received = message
        Assert.Equal({ Topic = topic; Payload = "hello" }, received)
        connection.Dispose()
    }

[<Fact(Explicit = true)>]
let ``Zigbee2Mqtt bridge device report`` () =
    task {
        use system = ActorSystem.Create "mqtt-connector-tests"
        let! connection = MqttConnector.connect host port TestContext.Current.CancellationToken
        let! messages = connection.Subscribe "zigbee2mqtt/bridge/devices"
        let! state = firstMessage system messages

        let result = JsonDocument.Parse(state.Payload)

        Assert.Equal(JsonValueKind.Array, result.RootElement.ValueKind)
        connection.Dispose()
    }

[<Fact(Explicit = true)>]
let ``Zigbee2MQTT bridge reports online`` () =
    task {
        use system = ActorSystem.Create "mqtt-connector-tests"
        let! connection = MqttConnector.connect host port TestContext.Current.CancellationToken
        let! messages = connection.Subscribe "zigbee2mqtt/bridge/state"

        let! state = firstMessage system messages

        Assert.Contains("online", state.Payload)
        connection.Dispose()
    }

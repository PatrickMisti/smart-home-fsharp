/// Manual checks against a real MQTT broker. They are explicit, so a plain `dotnet test` skips them.
/// Run them with: dotnet test --project tests/Api.Tests -- --explicit only
/// Broker address comes from MQTT_HOST and MQTT_PORT (default localhost:1883).
module Api.Tests.MqttConnectorTests

open System
open System.Text.Json
open System.Threading.Tasks
open Xunit
open Api
open Api.Mqtt

let private host = Environment.GetEnvironmentVariable "MQTT_HOST" |> Option.ofObj |> Option.defaultValue "rasp5"

let private port =
    Environment.GetEnvironmentVariable "MQTT_PORT" |> Option.ofObj |> Option.map int |> Option.defaultValue 1883

let private receiveTimeout = TimeSpan.FromSeconds 5.0

/// A unique topic outside zigbee2mqtt/ so the checks never switch real devices.
let private testTopic name = $"zigbee2mqtt/bridge/{name}"

let private firstMessage (messages: IObservable<Message>) =
    let received = TaskCompletionSource<Message>()
    let subscription = messages.Subscribe(received.TrySetResult >> ignore)

    task {
        use _ = subscription
        return! received.Task.WaitAsync(receiveTimeout, TestContext.Current.CancellationToken)
    }

[<Fact(Explicit = true)>]
let ``Published message reaches subscriber of the same topic`` () =
    task {
        let! connection = MqttConnector.connect host port
        let topic = testTopic "roundtrip"
        let! messages = connection.Subscribe topic
        let message = firstMessage messages

        do! connection.Publish topic "hello"

        let! received = message
        Assert.Equal({ Topic = topic; Payload = "hello" }, received)
        connection.Dispose()
    }

[<Fact(Explicit = true)>]
let ``Zigbee2Mqtt bridge device report`` () =
    task {
        let! connection = MqttConnector.connect host port
        let! messages = connection.Subscribe "zigbee2mqtt/bridge/devices"
        let! state = firstMessage messages

        let result = JsonDocument.Parse(state.Payload)

        Assert.Equal(JsonValueKind.Array, result.RootElement.ValueKind)
        connection.Dispose()
    }

[<Fact(Explicit = true)>]
let ``Zigbee2MQTT bridge reports online`` () =
    task {
        let! connection = MqttConnector.connect host port
        let! messages = connection.Subscribe "zigbee2mqtt/bridge/state"

        let! state = firstMessage messages

        Assert.Contains("online", state.Payload)
        connection.Dispose()
    }

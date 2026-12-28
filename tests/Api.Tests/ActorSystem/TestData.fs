module Api.Tests.ActorSystem.TestData

open System.Collections.Generic
open System.Text.Json
open Microsoft.Extensions.Configuration
open Api.Tests.Mock
open Shared.Zigbee.Domain
open Api.Mqtt
open Api.Builder.Connectors
open Api.Mqtt.Parser
open Api.Stub
open Akka.TestKit
open Api.Builder.Messages

let private parseDevices (json: string) : Device list =
    match json |> JsonDocument.Parse |> _.RootElement |> ZigbeeToDomainParser.devices with
    | Ok devices -> devices
    | Error error -> failwith error

let idsOf (devices: Device list) : Set<string> = devices |> List.map (_.Address >> IeeeAddress.value) |> Set.ofList

let devices: Device list = parseDevices ZigbeeJson.zigbeeDevicesJson

let bridgeDevicesMessage: Message =
    { Topic = StubConnector.DeviceTopic; Payload = ZigbeeJson.zigbeeDevicesJson }

/// The stub connector reports its own device list, which differs from the fixture above.
let stubDevices: Device list = parseDevices StubData.zigbeeDevicesJson

let stubBridgeDevicesMessage: Message =
    { Topic = StubConnector.DeviceTopic; Payload = StubData.zigbeeDevicesJson }

let configurationOf (values: (string * string) list) : IConfiguration =
    ConfigurationBuilder()
        .AddInMemoryCollection([ for key, value in values -> KeyValuePair<string, string | null>(key, value) ])
        .Build()

/// Uses the stub connector, so no MQTT broker is needed.
let stubMqttAddress: MqttAddress = { Host = "localhost"; Port = 1883; UseStab = true }

let stubMqttConfiguration: IConfiguration =
    configurationOf
        [ "MqttConnection:Host", stubMqttAddress.Host
          "MqttConnection:Port", string stubMqttAddress.Port
          "MqttConnection:UseStab", "true" ]

/// Answers every ask for a bridge device like a device actor does, and returns the envelopes in arrival order.
let confirmDevices (shard: TestProbe) (devices: Device list) : DeviceEnvelope list =
    [ for _ in devices do
          let envelope = shard.ExpectMsg<DeviceEnvelope>()
          shard.Reply DeviceRegistered
          envelope ]

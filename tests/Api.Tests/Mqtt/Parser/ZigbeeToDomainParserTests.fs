module Api.Tests.Mqtt.Parser.ZigbeeToDomainParserTests

open System
open System.Text.Json
open Xunit
open Api.Tests.Mock
open Shared.Zigbee.Domain
open Api.Mqtt.Parser

let private parse (json: string) = JsonDocument.Parse(json).RootElement

let private okOrFail result =
    match result with
    | Ok value -> value
    | Error error -> failwith error

let private allDevices () =
    ZigbeeJson.zigbeeDevicesJson |> parse |> ZigbeeToDomainParser.devices |> okOrFail

let private deviceNamed name =
    allDevices () |> List.find (fun device -> FriendlyName.value device.FriendlyName = name)

let private exposeWithProperty property exposes =
    exposes |> List.find (fun expose -> expose.Meta.Property = property)

let private address = IeeeAddress.tryParse "0xb0e8e8fffe096f19" |> okOrFail

[<Fact>]
let ``Every device of the bridge devices payload is decoded`` () =
    let devices = allDevices ()

    Assert.Equal(6, devices.Length)
    Assert.All(devices, fun device -> Assert.Equal(Successful, device.Interview))

[<Fact>]
let ``Coordinator has no vendor, model or exposes`` () =
    let coordinator = deviceNamed "Coordinator"

    Assert.Equal(Coordinator, coordinator.Role)
    Assert.Equal(None, coordinator.Vendor)
    Assert.Equal(None, coordinator.Model)
    Assert.Empty coordinator.Exposes

[<Fact>]
let ``Temperature sensor exposes temperature in degrees celsius`` () =
    let sensor = deviceNamed "environment/temp"
    let temperature = exposeWithProperty "temperature" sensor.Exposes

    Assert.Equal(Some "SONOFF", sensor.Vendor)
    Assert.Equal(Some "SNZB-02P", sensor.Model)
    Assert.Equal(EndDevice, sensor.Role)
    Assert.Equal(Numeric { Unit = Some "°C"; Min = None; Max = None; Step = None }, temperature.Kind)
    Assert.False temperature.Meta.Access.Settable

[<Fact>]
let ``Button exposes its actions as enumeration`` () =
    let button = deviceNamed "button/living_room"
    let action = exposeWithProperty "action" button.Exposes

    Assert.Equal(Enumeration [ "single"; "double"; "long" ], action.Kind)

[<Fact>]
let ``Light switch has a settable on off state inside its switch expose`` () =
    let lightSwitch = deviceNamed "switch/living_room"
    let state = Device.settableExposes lightSwitch.Exposes |> exposeWithProperty "state"

    Assert.Equal(Binary(TextValue "ON", TextValue "OFF"), state.Kind)

[<Fact>]
let ``Power strip switches carry their endpoint`` () =
    let strip = deviceNamed "plug/shelly"
    let secondState = Device.settableExposes strip.Exposes |> exposeWithProperty "state_2"

    Assert.Equal(Router, strip.Role)
    Assert.Equal(Some "2", secondState.Meta.Endpoint)

[<Fact>]
let ``Device with invalid ieee address is rejected`` () =
    let json = """{ "ieee_address": "0x12", "friendly_name": "x", "type": "Router", "supported": true, "interview_state": "SUCCESSFUL" }"""

    match json |> parse |> ZigbeeToDomainParser.convertToDevice with
    | Ok _ -> failwith "expected an error"
    | Error error -> Assert.Contains("invalid ieee_address", error)

[<Fact>]
let ``Unknown expose type is rejected`` () =
    let json = """{ "type": "hologram" }"""

    match json |> parse |> ZigbeeToDomainParser.expose with
    | Ok _ -> failwith "expected an error"
    | Error error -> Assert.Contains("hologram", error)

[<Fact>]
let ``Device state keeps scalar values and skips nested objects`` () =
    let json = """{ "temperature": 21.5, "state_1": "OFF", "child_lock": false, "update": { "state": "idle" } }"""
    let receivedAt = DateTimeOffset(2026, 12, 11, 20, 0, 0, TimeSpan.Zero)

    let state = json |> parse |> ZigbeeToDomainParser.deviceState receivedAt |> okOrFail

    Assert.Equal(receivedAt, state.ReceivedAt)
    Assert.Equal<Map<string, Scalar>>(
        Map [ "temperature", NumberValue 21.5; "state_1", TextValue "OFF"; "child_lock", BoolValue false ],
        state.Values
    )

[<Fact>]
let ``Bridge state online and offline are decoded`` () =
    Assert.Equal(Online, """{ "state": "online" }""" |> parse |> ZigbeeToDomainParser.connection |> okOrFail)
    Assert.Equal(Offline, """{ "state": "offline" }""" |> parse |> ZigbeeToDomainParser.connection |> okOrFail)

[<Fact>]
let ``Device joined event carries address and friendly name`` () =
    let json = """{ "type": "device_joined", "data": { "ieee_address": "0xb0e8e8fffe096f19", "friendly_name": "environment/temp" } }"""
    let friendlyName = FriendlyName.tryParse "environment/temp" |> okOrFail

    let event = json |> parse |> ZigbeeToDomainParser.bridgeEvent |> okOrFail

    Assert.Equal(Some(DeviceJoined(address, friendlyName)), event)

[<Fact>]
let ``Device leave event is decoded`` () =
    let json = """{ "type": "device_leave", "data": { "ieee_address": "0xb0e8e8fffe096f19", "friendly_name": "environment/temp" } }"""

    Assert.Equal(Some(DeviceLeft address), json |> parse |> ZigbeeToDomainParser.bridgeEvent |> okOrFail)

[<Fact>]
let ``Bridge events the domain does not model are ignored`` () =
    let json = """{ "type": "device_interview", "data": { "ieee_address": "0xb0e8e8fffe096f19", "status": "started" } }"""

    Assert.Equal(None, json |> parse |> ZigbeeToDomainParser.bridgeEvent |> okOrFail)

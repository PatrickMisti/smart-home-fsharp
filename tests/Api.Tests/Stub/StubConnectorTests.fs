module Api.Tests.Stub.StubConnectorTests

open System
open System.Text.Json
open Xunit
open Shared.Zigbee.Domain
open Api.Mqtt.Parser
open Api.Stub

let private parse (json: string) = JsonDocument.Parse(json).RootElement

let private okOrFail result =
    match result with
    | Ok value -> value
    | Error error -> failwith error

[<Fact>]
let ``Stub device list contains only the Shelly power strip`` () =
    let devices = StubData.zigbeeDevicesJson |> parse |> ZigbeeToDomainParser.devices |> okOrFail

    Assert.Equal<string list>([ "plug/shelly" ], devices |> List.map (fun device -> FriendlyName.value device.FriendlyName))

[<Fact>]
let ``Random power change draws no power on switched off channels`` () =
    let state =
        StubConnector.randomPowerChange (Random 42)
        |> parse
        |> ZigbeeToDomainParser.deviceState DateTimeOffset.UnixEpoch
        |> okOrFail

    for channel in 1..4 do
        match state.Values[$"state_{channel}"], state.Values[$"power_{channel}"] with
        | TextValue "OFF", power -> Assert.Equal(NumberValue 0.0, power)
        | TextValue "ON", NumberValue watts -> Assert.InRange(watts, 0.0, 2300.0)
        | other -> failwith $"unexpected channel values: %A{other}"

[<Fact>]
let ``Random power change is repeatable with the same seed`` () =
    Assert.Equal(StubConnector.randomPowerChange (Random 7), StubConnector.randomPowerChange (Random 7))

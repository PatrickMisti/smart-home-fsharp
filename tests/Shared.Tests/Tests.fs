module Shared.Tests.Tests

open System
open Xunit
open Shared.Tests.Stubs
open Shared.Zigbee.ZigbeeToDomainParser
open Shared.Zigbee.Domain
open System.Text.Json


//[<Fact>]
//let ``Parse DeviceJson to Domain`` () =
//    let devices = ZigbeeJson.zigbeeDevicesJson
//    let deviceList = Decode.decodeDeviceState(devices)
//   match deviceList with
//    | Ok devices -> Assert.True
//    | Error ex -> Assert.False

let log = Option.ofObj TestContext.Current.TestOutputHelper


let decode(decodeDevice: JsonElement): Result<Device, string> =
    Error "tests"

[<Fact>]
let ``Json test`` () = 
    use value = JsonDocument.Parse(ZigbeeJson.zigbeeDevicesJson)

    match value.RootElement.ValueKind with
    | JsonValueKind.Array as s -> 
         log.Value.WriteLine "Array tests"
    | _ -> log.Value.WriteLine "kein array"

    value.RootElement.EnumerateArray()
    //|> Seq.map (fun s -> )


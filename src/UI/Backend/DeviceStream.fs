module UI.Backend.DeviceStream

open System
open Fable.SimpleJson
open Shared.Zigbee.Domain

type DeviceStreamEvent =
    | Connected
    | Disconnected
    | DeviceChanged of Device * DeviceState
    | InvalidMessage of error: string

[<Literal>]
let private Url = "/api/device-stream"

// Fable 5.1 and newer report option as a union, which SimpleJson 3.24 cannot decode.
// Keep the Fable version in dotnet-tools.json below 5.1 until SimpleJson supports it.
let private decode (json: string) : DeviceStreamEvent =
    match Json.tryParseAs<Device * DeviceState> json with
    | Ok change -> DeviceChanged change
    | Error error -> InvalidMessage error

/// The server sends every known device first and then each change.
let subscribe (onEvent: DeviceStreamEvent -> unit) : IDisposable =
    EventSource.connect
        Url
        { OnOpen = fun () -> onEvent Connected
          OnMessage = decode >> onEvent
          OnDisconnect = fun () -> onEvent Disconnected }

module Api.Mqtt.Parser.Patterns

open Shared.Zigbee.Domain

let (|DeviceRole|_|) (s: string) =
    match s with
    | "Coordinator" -> Some Coordinator
    | "Router" -> Some Router
    | "EndDevice" -> Some EndDevice
    | _ -> None

let (|InterviewState|) (s: string) =
    match s with
    | "PENDING" -> Pending
    | "SUCCESSFUL" -> Successful
    | "FAILED" -> Failed
    | other -> Other other

let (|BridgeConnection|_|) (s: string) =
    match s with
    | "online" -> Some Online
    | "offline" -> Some Offline
    | _ -> None


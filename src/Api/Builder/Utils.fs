namespace Api.Builder.Utils

open Microsoft.Extensions.Configuration
open System.Text.Json
open Shared.Zigbee.Domain
open Akka.Actor


module ConfigUtils =
    let loadFromAppsettings<'T when 'T: not struct and 'T: not null>(search: string) (config: IConfiguration): 'T =
        match config.GetSection(search).Get<'T>() with
        | NonNull r -> r 
        | _ -> failwith $"Could not found config: {search}"

module GeneralUtils =
    type DeviceArc = {
        Id: IeeeAddress
        Friendly: FriendlyName
    }

    type JsonPayload =
    | JsonArray of JsonElement
    | JsonObject of JsonElement

    let ofChoice(choice: Choice<'T,exn>): Result<'T,exn> =
        match choice with
        | Choice1Of2 value -> Ok value
        | Choice2Of2 value -> Error value

    let toJson(message: string): Result<JsonPayload, string> =
        try
            use document = JsonDocument.Parse message
            let root = document.RootElement.Clone()
            match root.ValueKind with
            | JsonValueKind.Array as e -> Ok(JsonArray root)
            | JsonValueKind.Object as a -> Ok(JsonObject root)
            | kind -> Error $"Expected a Json array or object, got {kind}"
        with
            :? JsonException as ex -> Error $"Invalid Json: {ex.Message}"

module Topics =
    [<Literal>]
    let allDeviceStates = "device-states"

    let deviceStateWithString(address: string): string =
        $"device-state/{address}"
    let deviceWithString(address: string): string =
        $"device/{address}"
    let deviceState (address: IeeeAddress): string =
        deviceStateWithString(IeeeAddress.value address)

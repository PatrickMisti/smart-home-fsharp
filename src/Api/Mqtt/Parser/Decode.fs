module Api.Mqtt.Parser.Decode

open System.Text.Json
open Shared.Zigbee.Domain
open Api.Builder

let private kindError (name: string) (expected: string) (e: JsonElement) =
    Error $"field {name}: expected {expected}, got {e.ValueKind}"

let fieldJsonElement (name: string) (e: JsonElement) : Result<JsonElement, string> =
    match e.TryGetProperty name with
    | true, value -> Ok value
    | false, _ -> Error $"missing field {name}"

/// Zigbee2MQTT leaves out optional fields and sometimes sends null for them.
let optionalJsonElement (name: string) (e: JsonElement) : JsonElement option =
    match e.TryGetProperty name with
    | true, value when value.ValueKind <> JsonValueKind.Null -> Some value
    | _ -> None

let asString (name: string) (e: JsonElement) : Result<string, string> =
    match e.ValueKind with
    | JsonValueKind.String -> Ok(nonNull (e.GetString()))
    | _ -> kindError name "string" e

let asBoolean (name: string) (e: JsonElement) : Result<bool, string> =
    match e.ValueKind with
    | JsonValueKind.True -> Ok true
    | JsonValueKind.False -> Ok false
    | _ -> kindError name "boolean" e

let asFloat (name: string) (e: JsonElement) : Result<float, string> =
    match e.ValueKind with
    | JsonValueKind.Number -> Ok(e.GetDouble())
    | _ -> kindError name "number" e

let asInt (name: string) (e: JsonElement) : Result<int, string> =
    match e.ValueKind, e.TryGetInt32() with
    | JsonValueKind.Number, (true, n) -> Ok n
    | _ -> kindError name "integer" e

let asScalar (name: string) (e: JsonElement) : Result<Scalar, string> =
    match e.ValueKind with
    | JsonValueKind.String -> Ok(TextValue(nonNull (e.GetString())))
    | JsonValueKind.Number -> Ok(NumberValue(e.GetDouble()))
    | JsonValueKind.True -> Ok(BoolValue true)
    | JsonValueKind.False -> Ok(BoolValue false)
    | _ -> kindError name "string, number or boolean" e

let asList (name: string) (decodeItem: JsonElement -> Result<'T, string>) (e: JsonElement) : Result<'T list, string> =
    match e.ValueKind with
    | JsonValueKind.Array ->
        let folder item acc =
            result {
                let! decoded = decodeItem item
                let! rest = acc
                return decoded :: rest
            }
        Seq.foldBack folder (e.EnumerateArray()) (Ok [])
    | _ -> kindError name "array" e

let field (name: string) (decode: string -> JsonElement -> Result<'T, string>) (e: JsonElement) : Result<'T, string> =
    e |> fieldJsonElement name |> Result.bind (decode name)

let optionalField (name: string) (decode: string -> JsonElement -> Result<'T, string>) (e: JsonElement) : Result<'T option, string> =
    match optionalJsonElement name e with
    | Some value -> decode name value |> Result.map Some
    | None -> Ok None

let fieldString (name: string) (e: JsonElement) : Result<string, string> = field name asString e

let fieldBoolean (name: string) (e: JsonElement) : Result<bool, string> = field name asBoolean e

let fieldIeeeAddress (e: JsonElement) : Result<IeeeAddress, string> =
    e |> fieldString "ieee_address" |> Result.bind IeeeAddress.tryParse

let fieldFriendlyName (e: JsonElement) : Result<FriendlyName, string> =
    e |> fieldString "friendly_name" |> Result.bind FriendlyName.tryParse

let fieldDeviceRole (e: JsonElement) : Result<DeviceRole, string> =
    e
    |> fieldString "type"
    |> Result.bind (function
        | Patterns.DeviceRole role -> Ok role
        | other -> Error $"invalid device role: {other}")

let fieldInterviewState (e: JsonElement) : Result<InterviewState, string> =
    e |> fieldString "interview_state" |> Result.map (fun (Patterns.InterviewState state) -> state)

let fieldSupported (e: JsonElement) : Result<bool, string> = fieldBoolean "supported" e

let fieldDisabled (e: JsonElement) : Result<bool, string> =
    e |> optionalField "disabled" asBoolean |> Result.map (Option.defaultValue false)


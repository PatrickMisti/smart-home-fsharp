module Api.Mqtt.Parser.ZigbeeToDomainParser

open System
open System.Text.Json
open Shared.Zigbee.Domain
open Api.Builder

let private optionalString name e =
    e |> Decode.optionalField name Decode.asString |> Result.map (Option.defaultValue "")

/// Switch exposes carry neither name, label nor access, so every meta field is optional.
let exposeMeta (e: JsonElement) : Result<ExposeMeta, string> =
    result {
        let! name = optionalString "name" e
        let! property = optionalString "property" e
        let! label = optionalString "label" e
        let! description = optionalString "description" e
        let! category = Decode.optionalField "category" Decode.asString e
        let! access = Decode.optionalField "access" Decode.asInt e
        let! endpoint = Decode.optionalField "endpoint" Decode.asString e

        return
            { Name = name
              Property = property
              Label = label
              Description = description
              Category = category
              Access = access |> Option.defaultValue 0 |> Access.ofFlags
              Endpoint = endpoint }
    }

let numericRange (e: JsonElement) : Result<NumericRange, string> =
    result {
        let! unit = Decode.optionalField "unit" Decode.asString e
        let! min = Decode.optionalField "value_min" Decode.asFloat e
        let! max = Decode.optionalField "value_max" Decode.asFloat e
        let! step = Decode.optionalField "value_step" Decode.asFloat e
        return { Unit = unit; Min = min; Max = max; Step = step }
    }

let rec expose (e: JsonElement) : Result<Expose, string> =
    result {
        let! meta = exposeMeta e
        let! kind = exposeKind e
        return { Meta = meta; Kind = kind }
    }

and exposeKind (e: JsonElement) : Result<ExposeKind, string> =
    let features () = Decode.field "features" (fun name -> Decode.asList name expose) e

    result {
        let! exposeType = Decode.fieldString "type" e

        match exposeType with
        | "numeric" -> return! numericRange e |> Result.map Numeric
        | "enum" -> return! Decode.field "values" (fun name -> Decode.asList name (Decode.asString name)) e |> Result.map Enumeration
        | "binary" ->
            let! valueOn = Decode.field "value_on" Decode.asScalar e
            let! valueOff = Decode.field "value_off" Decode.asScalar e
            return Binary(valueOn, valueOff)
        | "text" -> return FreeText
        | "switch" -> return! features () |> Result.map Switch
        | "composite" -> return! features () |> Result.map Composite
        | other -> return! Error $"unsupported expose type: {other}"
    }

/// The coordinator has no definition, so vendor, description and exposes are absent there.
let convertToDevice (e: JsonElement) : Result<Device, string> =
    let definition = Decode.optionalJsonElement "definition" e

    let fromDefinition decode =
        match definition with
        | Some d -> decode d |> Result.map Some
        | None -> Ok None

    result {
        let! address = Decode.fieldIeeeAddress e
        let! friendlyName = Decode.fieldFriendlyName e
        let! role = Decode.fieldDeviceRole e
        let! model = Decode.optionalField "model_id" Decode.asString e
        let! supported = Decode.fieldSupported e
        let! disabled = Decode.fieldDisabled e
        let! interview = Decode.fieldInterviewState e
        let! vendor = fromDefinition (Decode.fieldString "vendor")
        let! description = fromDefinition (Decode.fieldString "description")
        let! exposes = fromDefinition (Decode.field "exposes" (fun name -> Decode.asList name expose))

        return
            { Address = address
              FriendlyName = friendlyName
              Role = role
              Vendor = vendor
              Model = model
              Description = description
              Supported = supported
              Disabled = disabled
              Interview = interview
              Exposes = exposes |> Option.defaultValue [] }
    }
    |> Result.mapError (fun error ->
        let address = Decode.fieldString "ieee_address" e |> Result.defaultValue "unknown"
        $"device {address}: {error}")

/// Payload of zigbee2mqtt/bridge/devices.
let devices (e: JsonElement) : Result<Device list, string> = Decode.asList "devices" convertToDevice e

/// Payload of zigbee2mqtt/<friendly_name>. Nested objects such as "update" are not scalar values and are skipped.
let deviceState (address: IeeeAddress) (receivedAt: DateTimeOffset) (e: JsonElement) : Result<DeviceState, string> =
    match e.ValueKind with
    | JsonValueKind.Object ->
        let values =
            e.EnumerateObject()
            |> Seq.choose (fun property ->
                Decode.asScalar property.Name property.Value
                |> Result.toOption
                |> Option.map (fun value -> property.Name, value))
            |> Map.ofSeq

        Ok { Address = address; Values = values; ReceivedAt = receivedAt }
    | kind -> Error $"device state: expected object, got {kind}"

/// Payload of zigbee2mqtt/bridge/state and zigbee2mqtt/<friendly_name>/availability.
let connection (e: JsonElement) : Result<BridgeConnection, string> =
    e
    |> Decode.fieldString "state"
    |> Result.bind (function
        | Patterns.BridgeConnection connection -> Ok connection
        | other -> Error $"invalid connection state: {other}")

/// Payload of zigbee2mqtt/bridge/event. Events the domain does not model, such as device_interview, give None.
let bridgeEvent (e: JsonElement) : Result<BridgeEvent option, string> =
    result {
        let! eventType = Decode.fieldString "type" e
        let! data = Decode.fieldJsonElement "data" e

        match eventType with
        | "device_joined" ->
            let! address = Decode.fieldIeeeAddress data
            let! friendlyName = Decode.fieldFriendlyName data
            return Some(DeviceJoined(address, friendlyName))
        | "device_leave" ->
            let! address = Decode.fieldIeeeAddress data
            return Some(DeviceLeft address)
        | _ -> return None
    }

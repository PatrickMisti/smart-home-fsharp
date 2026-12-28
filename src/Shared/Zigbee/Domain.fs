module Shared.Zigbee.Domain

open System

// ---------- Identity ----------

/// Stable key of a device (EUI-64), for example 0x00124b0031df1e9f
[<Struct>]
type IeeeAddress = private IeeeAddress of string

module IeeeAddress =
    // Uri.IsHexDigit is not available in Fable.
    let private isHexDigit (character: char) : bool =
        "0123456789abcdef".Contains(Char.ToLowerInvariant character)

    let tryParse (s: string) : Result<IeeeAddress,string> =
        if s.Length = 18
           && s.StartsWith("0x", StringComparison.OrdinalIgnoreCase)
           && s.[2..] |> Seq.forall isHexDigit
        then Ok(IeeeAddress(s.ToLowerInvariant()))
        else Error "invalid ieee_address" 

    let value (IeeeAddress s) = s

/// Name used in the MQTT topic. It can be renamed, so never use it as a key.
[<Struct>]
type FriendlyName = private FriendlyName of string

module FriendlyName =
    let tryParse (s: string) : Result<FriendlyName,string> =
        if String.IsNullOrWhiteSpace s || s.Contains '+' || s.Contains '#'
        then Error "invalid friendly_name"
        else Ok(FriendlyName s)

    let value (FriendlyName s) = s

// ---------- Values & capabilities ----------

type Scalar =
    | TextValue of string
    | NumberValue of float
    | BoolValue of bool

/// Access flags as defined by Zigbee2MQTT: 1 = published, 2 = settable, 4 = gettable
type Access = { Published: bool; Settable: bool; Gettable: bool }

module Access =
    let ofFlags (n: int) =
        { Published = n &&& 1 <> 0
          Settable = n &&& 2 <> 0
          Gettable = n &&& 4 <> 0 }

type ExposeMeta =
    { Name: string
      Property: string
      Label: string
      Description: string
      Category: string option   // "config" | "diagnostic" | None
      Access: Access
      Endpoint: string option }

type NumericRange =
    { Unit: string option
      Min: float option
      Max: float option
      Step: float option }

type ExposeKind =
    | Numeric of NumericRange
    | Enumeration of values: string list
    | Binary of valueOn: Scalar * valueOff: Scalar
    | FreeText
    | Switch of features: Expose list
    | Composite of features: Expose list

and Expose = { Meta: ExposeMeta; Kind: ExposeKind }

// ---------- Devices ----------

type DeviceRole =
    | Coordinator
    | Router
    | EndDevice

type InterviewState =
    | Pending
    | Successful
    | Failed
    | Other of string

type Device =
    { Address: IeeeAddress
      FriendlyName: FriendlyName
      Role: DeviceRole
      Vendor: string option     // The coordinator has no definition
      Model: string option
      Description: string option
      Supported: bool
      Disabled: bool
      Interview: InterviewState
      Exposes: Expose list }

module Device =
    /// All exposes, including those nested in Switch and Composite
    let rec allExposes (exposes: Expose list) : Expose list =
        exposes
        |> List.collect (fun expose ->
            match expose.Kind with
            | Switch features
            | Composite features -> expose :: allExposes features
            | Numeric _
            | Enumeration _
            | Binary _
            | FreeText -> [ expose ])

    /// Properties that can be read over MQTT. A composite is read as a whole, so its features are left out.
    let rec gettableProperties (exposes: Expose list) : string list =
        exposes
        |> List.collect (fun expose ->
            match expose.Kind with
            | Switch features -> gettableProperties features
            | Composite _
            | Numeric _
            | Enumeration _
            | Binary _
            | FreeText -> if expose.Meta.Access.Gettable then [ expose.Meta.Property ] else [])
        |> List.distinct

    /// All exposes that can be set over MQTT, including those nested in Switch and Composite
    let rec settableExposes (exposes: Expose list) : Expose list =
        exposes
        |> List.collect (fun e ->
            let own = if e.Meta.Access.Settable then [ e ] else []
            match e.Kind with
            | Switch fs | Composite fs -> own @ settableExposes fs
            | _ -> own)

// ---------- Runtime ----------

type BridgeConnection =
    | Online
    | Offline

/// Last known state of a device, taken from its base topic
type DeviceState =
    { Values: Map<string, Scalar>
      ReceivedAt: DateTimeOffset
      /// Comes from the separate availability topic. None until it was reported.
      Availability: BridgeConnection option }

/// Events from zigbee2mqtt/bridge/event
type BridgeEvent =
    | DeviceJoined of IeeeAddress * FriendlyName
    | DeviceLeft of IeeeAddress
    | DeviceRemoved of IeeeAddress
    | DeviceRenamed of IeeeAddress * FriendlyName


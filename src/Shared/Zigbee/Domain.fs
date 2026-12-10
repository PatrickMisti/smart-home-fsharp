module Shared.Zigbee.Domain

open System

// ---------- Identität ----------

/// Stabiler Schlüssel eines Geräts (EUI-64), z. B. 0x00124b0031df1e9f
[<Struct>]
type IeeeAddress = private IeeeAddress of string

module IeeeAddress =
    let tryParse (s: string) : Result<IeeeAddress,string> =
        if s.Length = 18
           && s.StartsWith("0x", StringComparison.OrdinalIgnoreCase)
           && s.[2..] |> Seq.forall Uri.IsHexDigit
        then Ok(IeeeAddress(s.ToLowerInvariant()))
        else Error "invalid ieee_address" 

    let value (IeeeAddress s) = s

/// Name, der im MQTT-Topic verwendet wird. Änderbar, daher nie als Schlüssel nutzen.
[<Struct>]
type FriendlyName = private FriendlyName of string

module FriendlyName =
    let tryParse (s: string) : Result<FriendlyName,string> =
        if String.IsNullOrWhiteSpace s || s.Contains '+' || s.Contains '#'
        then Error "invalid friendly_name"
        else Ok(FriendlyName s)

    let value (FriendlyName s) = s

// ---------- Werte & Fähigkeiten ----------

type Scalar =
    | TextValue of string
    | NumberValue of float
    | BoolValue of bool

/// Zugriffsrechte laut Zigbee2MQTT: 1 = published, 2 = settable, 4 = gettable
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

// ---------- Geräte ----------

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
      Vendor: string option     // Coordinator hat keine Definition
      Model: string option
      Description: string option
      Supported: bool
      Disabled: bool
      Interview: InterviewState
      Exposes: Expose list }

module Device =
    /// Alle Fähigkeiten, die man über MQTT setzen kann (rekursiv in Switch/Composite)
    let rec settableExposes (exposes: Expose list) : Expose list =
        exposes
        |> List.collect (fun e ->
            let own = if e.Meta.Access.Settable then [ e ] else []
            match e.Kind with
            | Switch fs | Composite fs -> own @ settableExposes fs
            | _ -> own)

// ---------- Laufzeit ----------

/// Letzter bekannter Zustand eines Geräts (aus dem Basis-Topic)
type DeviceState =
    { Address: IeeeAddress
      Values: Map<string, Scalar>
      ReceivedAt: DateTimeOffset }

type BridgeConnection =
    | Online
    | Offline

/// Ereignisse aus zigbee2mqtt/bridge/event
type BridgeEvent =
    | DeviceJoined of IeeeAddress * FriendlyName
    | DeviceLeft of IeeeAddress
    | DeviceRemoved of IeeeAddress
    | DeviceRenamed of IeeeAddress * FriendlyName


module UI.Widgets.DeviceWidget

open System
open Feliz
open Shared.Zigbee.Domain
open UI.Widgets.BadgeWidget
open UI.Widgets.ButtonWidget
open UI.Widgets.PropertyWidget

type RefreshStatus =
    | Ready
    | Refreshing
    | RefreshFailed of error: string

let private refreshButton (status: RefreshStatus) (onRefresh: unit -> unit) : ReactElement =
    match status with
    | Refreshing -> buttonWidget "Refreshing…" true onRefresh
    | Ready
    | RefreshFailed _ -> buttonWidget "Refresh" false onRefresh

let private roleText (role: DeviceRole) : string =
    match role with
    | Coordinator -> "Coordinator"
    | Router -> "Router"
    | EndDevice -> "End device"

let private availabilityBadge (availability: BridgeConnection) : ReactElement =
    match availability with
    | Online -> badgeWidget Positive "Online"
    | Offline -> badgeWidget Warning "Offline"

let private modelText (device: Device) : string =
    match List.choose id [ device.Vendor; device.Model ] with
    | [] -> "Unknown model"
    | parts -> String.concat " · " parts

let private updatedText (state: DeviceState) : string =
    if state.Values.IsEmpty then
        "No state received yet"
    else
        let time = state.ReceivedAt.ToLocalTime().ToString "HH:mm:ss"
        $"Updated {time}"

let private scalarText (value: Scalar) : string =
    match value with
    | TextValue text -> text
    | NumberValue number -> string number
    | BoolValue true -> "Yes"
    | BoolValue false -> "No"

let private labelText (meta: ExposeMeta) : string =
    match meta.Endpoint with
    | Some endpoint -> $"{meta.Label} {endpoint}"
    | None -> meta.Label

let private valueText (expose: Expose) (value: Scalar) : string =
    match expose.Kind with
    | Numeric { Unit = Some unit } -> $"{scalarText value} {unit}"
    | _ -> scalarText value

let private stateProperty (exposes: Map<string, Expose>) (property: string, value: Scalar) : ReactElement =
    match exposes.TryFind property with
    | Some expose -> propertyWidget (labelText expose.Meta) (valueText expose value)
    | None -> propertyWidget property (scalarText value)

let private stateList (device: Device) (state: DeviceState) : ReactElement =
    let exposes =
        Device.allExposes device.Exposes
        |> List.map (fun expose -> expose.Meta.Property, expose)
        |> Map.ofList

    Html.dl [
        prop.className "device-state"
        prop.children (state.Values |> Map.toList |> List.map (stateProperty exposes))
    ]

let deviceWidget
    (device: Device)
    (state: DeviceState)
    (refreshStatus: RefreshStatus)
    (onRefresh: unit -> unit)
    : ReactElement =
    let address = IeeeAddress.value device.Address
    let canRefresh = not device.Disabled && not (Device.gettableProperties device.Exposes).IsEmpty

    Html.li [
        prop.key address
        prop.className "device"
        prop.children [
            Html.header [
                prop.className "device-header"
                prop.children [
                    Html.h2 (FriendlyName.value device.FriendlyName)
                    badgeWidget Neutral (roleText device.Role)
                    match state.Availability with
                    | Some availability -> availabilityBadge availability
                    | None -> Html.none
                    if device.Disabled then
                        badgeWidget Warning "Disabled"
                    if not device.Supported then
                        badgeWidget Warning "Unsupported"
                    if canRefresh then
                        refreshButton refreshStatus onRefresh
                ]
            ]
            Html.p [ prop.className "muted"; prop.text $"{modelText device} · {updatedText state}" ]
            Html.p [ prop.classes [ "muted"; "device-address" ]; prop.text address ]
            match refreshStatus with
            | RefreshFailed error -> Html.p [ prop.className "error"; prop.role "alert"; prop.text error ]
            | Ready
            | Refreshing -> Html.none
            if not state.Values.IsEmpty then
                stateList device state
        ]
    ]

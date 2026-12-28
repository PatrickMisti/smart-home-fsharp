module UI.Pages.DevicesPage

open Browser.Dom
open Elmish
open Feliz
open Shared.Zigbee.Domain
open UI.Backend
open UI.Backend.DeviceStream
open UI.Widgets.BadgeWidget
open UI.Widgets.DeviceWidget

// ---------- Model ----------

type Model =
    { IsConnected: bool
      Devices: Map<string, Device * DeviceState>
      Refreshes: Map<string, RefreshStatus> }

type Msg =
    | StreamEvent of DeviceStreamEvent
    | RefreshRequested of IeeeAddress
    | RefreshCompleted of IeeeAddress * Result<unit, string>

// ---------- Init / Update ----------

let init () : Model * Cmd<Msg> =
    { IsConnected = false; Devices = Map.empty; Refreshes = Map.empty }, Cmd.none

let private logInvalidMessage (error: string) : Cmd<Msg> =
    Cmd.ofEffect (fun _ -> console.error ("Invalid device stream message:", error))

let private setRefresh (address: IeeeAddress) (status: RefreshStatus) (model: Model) : Model =
    { model with Refreshes = model.Refreshes.Add(IeeeAddress.value address, status) }

let private refresh (address: IeeeAddress) : Cmd<Msg> =
    let completed result = RefreshCompleted(address, result)
    Cmd.OfAsync.either
        SmartHomeApi.smartHomeApi.refreshDeviceState
        address
        completed
        (fun _ -> completed (Error "The backend could not be reached"))

let update (msg: Msg) (model: Model) : Model * Cmd<Msg> =
    match msg with
    | StreamEvent Connected -> { model with IsConnected = true }, Cmd.none
    | StreamEvent Disconnected -> { model with IsConnected = false }, Cmd.none
    | StreamEvent(DeviceChanged(device, state)) ->
        let address = IeeeAddress.value device.Address
        { model with Devices = model.Devices.Add(address, (device, state)) }, Cmd.none
    | StreamEvent(InvalidMessage error) -> model, logInvalidMessage error
    | RefreshRequested address -> setRefresh address Refreshing model, refresh address
    | RefreshCompleted(address, Ok()) -> setRefresh address Ready model, Cmd.none
    | RefreshCompleted(address, Error error) -> setRefresh address (RefreshFailed error) model, Cmd.none

let subscribe (_: Model) : Sub<Msg> =
    [ [ "device-stream" ], fun dispatch -> DeviceStream.subscribe (StreamEvent >> dispatch) ]

// ---------- View ----------

let private header (model: Model) : ReactElement =
    Html.header [
        prop.className "page-header"
        prop.children [
            Html.h1 "Smart Home"
            Html.span [ prop.className "muted"; prop.text $"{model.Devices.Count} devices" ]
            if model.IsConnected then
                badgeWidget Positive "Live"
            else
                badgeWidget Warning "Connecting…"
        ]
    ]

let private deviceItem (model: Model) (dispatch: Msg -> unit) (device: Device, state: DeviceState) : ReactElement =
    let refreshStatus =
        model.Refreshes.TryFind(IeeeAddress.value device.Address) |> Option.defaultValue Ready

    deviceWidget device state refreshStatus (fun () -> dispatch (RefreshRequested device.Address))

let private deviceList (model: Model) (dispatch: Msg -> unit) : ReactElement =
    Html.ul [
        prop.className "device-list"
        prop.ariaLabel "Devices"
        prop.tabIndex 0
        prop.children (
            model.Devices.Values
            |> Seq.sortBy (fun (device, _) -> FriendlyName.value device.FriendlyName)
            |> Seq.map (deviceItem model dispatch)
        )
    ]

let view (model: Model) (dispatch: Msg -> unit) : ReactElement =
    Html.main [
        prop.className "page"
        prop.children [
            header model
            if model.Devices.IsEmpty then
                Html.p [ prop.className "muted"; prop.text "Waiting for devices…" ]
            else
                deviceList model dispatch
        ]
    ]

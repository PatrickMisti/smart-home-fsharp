module UI.Backend.SmartHomeApi

open Fable.Remoting.Client
open Shared

/// Typed proxy to the backend (Fable.Remoting).
let smartHomeApi: ISmartHomeApi =
    Remoting.createApi ()
    |> Remoting.withRouteBuilder Route.builder
    |> Remoting.buildProxy<ISmartHomeApi>

module UI.Backend.EventSource

open System
open Browser.Dom
open Fable.Core
open Fable.Core.JsInterop

[<Literal>]
let private Closed = 2

[<Literal>]
let private ReconnectDelayMs = 3000

[<Emit("new EventSource($0)")>]
let private createEventSource (url: string) : obj = jsNative

type Handlers =
    { OnOpen: unit -> unit
      OnMessage: string -> unit
      OnDisconnect: unit -> unit }

/// Keeps a server-sent event connection open until the result is disposed.
let connect (url: string) (handlers: Handlers) : IDisposable =
    let mutable source: obj = null
    let mutable reconnectTimer = 0.0

    let rec openSource () =
        source <- createEventSource url
        source?onopen <- fun _ -> handlers.OnOpen()
        source?onmessage <- fun event -> handlers.OnMessage event?data
        source?onerror <-
            fun _ ->
                handlers.OnDisconnect()
                // The browser retries network errors itself, but gives up after an HTTP error.
                if source?readyState = Closed then
                    reconnectTimer <- window.setTimeout (openSource, ReconnectDelayMs)

    openSource ()

    { new IDisposable with
        member _.Dispose() =
            window.clearTimeout reconnectTimer
            source?close () }

module Api.SmartHomeApi

open Shared

/// Server implementation of the remoting contract from Shared.
/// Returns static data until the devices come from the Akka actors.
let create () : ISmartHomeApi =
    { getDevices =
        fun () ->
            async {
                return
                    [ { Id = "lamp-1"; Name = "Wohnzimmer Lampe"; IsOnline = true }
                      { Id = "sensor-1"; Name = "Temperatursensor Bad"; IsOnline = false } ]
            } }

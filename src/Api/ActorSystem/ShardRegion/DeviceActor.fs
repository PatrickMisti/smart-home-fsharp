namespace Api.ActorSystem.ShardRegion

open Akka.FSharp
open Shared.Zigbee
open Serilog

[<AutoOpen>]
module Device =
    let log = Log.ForContext("Device", "DeviceActor")

module DeviceActor =
    type DeviceMsg =
    | DeviceState of Domain.DeviceState
    | Device of Domain.Device
    | DeviceRegistered
    | Ack
    | None

    type DeviceEnvelope = {
        DeviceId: string
        Msg: DeviceMsg
    }

    let defaultDeviceEnvelope = {DeviceId= ""; Msg = None}

    let create(deviceId: string) (system: Actor<DeviceMsg>) =
        let rec loop () = actor {
            match! system.Receive() with
            | Device s ->
                log.Information("Add device with ieee: {i} and deviceId is {d}", s.Address, deviceId)
                system.Sender() <! DeviceRegistered
                return! loop()
            | DeviceState s ->
                log.Information("Got state")
                system.Sender() <! Ack
                return! loop()
            | _ ->
                return! loop()
        }

        loop()

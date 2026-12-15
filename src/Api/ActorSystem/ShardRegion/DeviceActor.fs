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

    type DeviceEnvelope = {
        DeviceId: string
        Msg: DeviceMsg
    }

    let create(deviceId: string) (system: Actor<DeviceMsg>) =
        let rec loop () = actor {
            match! system.Receive() with
            | Device s ->
                log.Information("Add device with ieee: {i}", s.Address)
                system.Sender() <! DeviceRegistered
                return! loop()
            | _ ->
                return! loop()
        }

        loop()

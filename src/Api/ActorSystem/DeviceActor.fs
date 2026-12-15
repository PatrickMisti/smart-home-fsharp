namespace Api.ActorSystem

open Akka.FSharp
open Shared.Zigbee

module Device =
    ()

module DeviceActor =
    type DeviceMsg =
    | DeviceState of Domain.DeviceState

    type DeviceEnvelope = {
        DeviceId: string
        Msg: DeviceMsg
    }

    let create(deviceId: string) (system: Actor<DeviceMsg>) =
        let rec loop () = actor {
            let! msg = system.Receive()
            return! loop()
        }

        loop()

namespace Api.ActorSystem

open Akka.FSharp

module Device =
    ()

module DeviceActor =
    type DeviceMsg = class end

    type DeviceEnvelope = {
        DeviceId: string
        Message: DeviceMsg
    }

    let create(deviceId: string) (system: Actor<DeviceMsg>) =
        let rec loop () = actor {
            let! msg = system.Receive()
            return! loop()
        }

        loop()

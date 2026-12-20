namespace Api.ActorSystem.ShardRegion

open Akka.FSharp
open Shared.Zigbee
open Serilog
open System

[<AutoOpen>]
module Device =
    let log = Log.ForContext("Device", "DeviceActor")

    type State =
        {
            Config: Domain.Device
            Current: Domain.DeviceState
        }
        member private this.UpdateCurrent(newState: Domain.DeviceState): State =
            let merged =
                newState.Values
                |> Map.fold (
                    fun values key value ->
                        this.Current.Values
                        |> Map.change key (function _ -> Some value))
                    this.Current.Values
            { this with Current = { newState with Values = merged }}

        member this.UpdateCurrentState(other: Domain.DeviceState): State =
            if this.Current.ReceivedAt.CompareTo other.ReceivedAt < 0 then
                this.UpdateCurrent other
            else
                this

    let defaultDeviceState: Domain.DeviceState = {Values = Map.empty; ReceivedAt= DateTimeOffset.MinValue}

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
        let rec setup () = actor {
            match! system.Receive() with
            | Device s ->
                log.Information("Add device with deviceId is {d}", deviceId)
                system.Sender() <! DeviceRegistered
                return! idle({Config = s; Current = defaultDeviceState})
            | _ -> return! setup()
        }
        and idle(state: State) = actor {
            match! system.Receive() with
            | DeviceState s ->
                log.Information("Got state")
                
                system.Sender() <! Ack
                return! idle(state.UpdateCurrentState s)
            | _ ->
                return! idle(state)
        }

        setup()

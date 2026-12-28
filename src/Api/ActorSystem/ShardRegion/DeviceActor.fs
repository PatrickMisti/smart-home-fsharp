namespace Api.ActorSystem.ShardRegion

open Akka.FSharp
open Shared.Zigbee
open Serilog
open System
open Akka.Actor
open Akka.Cluster.Tools.PublishSubscribe
open Api.Builder
open Api.Builder.Utils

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
                        values
                        |> Map.change key (function _ -> Some value))
                    this.Current.Values
            { this with Current = { this.Current with Values = merged; ReceivedAt = newState.ReceivedAt }}

        member this.UpdateCurrentState(other: Domain.DeviceState): State =
            if this.Current.ReceivedAt.CompareTo other.ReceivedAt < 0 then
                this.UpdateCurrent other
            else
                this

        member this.UpdateAvailability(availability: Domain.BridgeConnection): State =
            { this with Current = { this.Current with Availability = Some availability }}

    // The browser cannot decode DateTimeOffset.MinValue.
    let defaultDeviceState: Domain.DeviceState = {Values = Map.empty; ReceivedAt= DateTimeOffset.UnixEpoch; Availability = None}

module DeviceActor =
    let create(deviceId: string) (mediator: IActorRef) (system: Actor<Messages.DeviceMsg>) =
        let publishOverview (state: State) =
            mediator <! Publish(
                Topics.allDeviceStates,
                Messages.GetCurrentDeviceAndState(state.Config, state.Current))

        let confirmRegistration (state: State) =
            system.Sender() <! Messages.DeviceRegistered
            mediator <! Publish(Topics.deviceWithString deviceId, Messages.GetCurrentDevice state.Config)
            publishOverview state

        let rec setup () = actor {
            match! system.Receive() with
            | Messages.Device s ->
                log.Information("Add device with deviceId is {d}", deviceId)
                let registered = {Config = s; Current = defaultDeviceState}
                confirmRegistration registered
                return! idle registered
            | _ -> return! setup()
        }
        and idle(state: State) = actor {
            match! system.Receive() with
            // Zigbee2MQTT repeats the device list, for example after a rename.
            | Messages.Device s ->
                let updated = { state with Config = s }
                confirmRegistration updated
                return! idle updated
            | Messages.DeviceState s ->
                log.Debug("Got state")
                let updated = state.UpdateCurrentState s
                system.Sender() <! Messages.Ack
                mediator <! Publish(Topics.deviceStateWithString deviceId, Messages.GetCurrentDeviceState(s))
                // todo check if needed
                publishOverview updated
                return! idle updated
            | Messages.Availability availability ->
                let updated = state.UpdateAvailability availability
                system.Sender() <! Messages.Ack
                publishOverview updated
                return! idle updated
            | Messages.RequestCurrentDeviceAndState ->
                system.Sender() <! Messages.GetCurrentDeviceAndState(state.Config, state.Current)
                return! idle(state)
            | _ ->
                return! idle(state)
        }

        setup()

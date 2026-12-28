namespace Api.ActorSystem

open Akka.Actor
open Akka.Cluster.Tools.PublishSubscribe
open Akka.FSharp
open Api.Builder
open Api.Builder.Utils
open Shared.Zigbee.Domain

/// Remembers the latest state of every device, so new subscribers do not have to wait for the next change.
module DeviceOverviewActor =
    type DeviceOverviewKey = class end

    type private State =
        { Devices: Map<IeeeAddress, Device * DeviceState>
          Subscribers: Set<IActorRef> }

    // A restarted device actor reports an empty state, which must not replace the known one.
    // Availability has its own topic, so it can be missing in a newer state.
    let private keepNewestState (known: (Device * DeviceState) option) (device: Device, state: DeviceState) =
        match known with
        | Some(_, current) ->
            let newest = if current.ReceivedAt > state.ReceivedAt then current else state
            device, { newest with Availability = state.Availability |> Option.orElse current.Availability }
        | None -> device, state

    let create (mediator: IActorRef) (system: Actor<obj>) =
        mediator <! Subscribe(Topics.allDeviceStates, system.Self)

        let rec running (state: State) = actor {
            match! system.Receive() with
            | :? Messages.DeviceOverviewMsg as message ->
                match message with
                | Messages.SubscribeDevices subscriber ->
                    system.Context.Watch subscriber |> ignore
                    for device in state.Devices.Values do
                        subscriber <! Messages.GetCurrentDeviceAndState device
                    return! running { state with Subscribers = state.Subscribers.Add subscriber }
            | :? Messages.RequestMsg as message ->
                match message with
                | Messages.GetCurrentDeviceAndState(device, deviceState) ->
                    let latest = keepNewestState (state.Devices.TryFind device.Address) (device, deviceState)
                    for subscriber in state.Subscribers do
                        subscriber <! Messages.GetCurrentDeviceAndState latest
                    return! running { state with Devices = state.Devices.Add(device.Address, latest) }
                | Messages.GetCurrentDevice _
                | Messages.GetCurrentDeviceState _ -> return! running state
            | :? Terminated as terminated ->
                return! running { state with Subscribers = state.Subscribers.Remove terminated.ActorRef }
            | _ -> return! running state
        }

        running { Devices = Map.empty; Subscribers = Set.empty }

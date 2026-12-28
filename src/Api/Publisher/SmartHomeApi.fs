module Api.Publisher.SmartHomeApi

open System
open System.Text.Json
open Akka.Actor
open Api.ActorSystem.Infrastructur
open Api.Builder.Messages
open Shared
open Shared.Zigbee.Domain

let private answerTimeout = TimeSpan.FromSeconds 3.0

/// Zigbee2MQTT reads every property named in the payload from the device and publishes the new state.
let private readCommand (device: Device) (properties: string list) : DispatcherMsg =
    let topic = $"{MqttTopic.BaseTopic}{FriendlyName.value device.FriendlyName}/get"
    let payload = JsonSerializer.Serialize(dict [ for property in properties -> property, "" ])
    PublishCommand(topic, payload)

let private refreshDeviceState (shard: IActorRef) (dispatcher: IActorRef) (address: IeeeAddress) =
    task {
        try
            let request = { DeviceId = IeeeAddress.value address; Msg = RequestCurrentDeviceAndState }
            match! shard.Ask<RequestMsg>(request, answerTimeout) with
            | GetCurrentDeviceAndState(device, _)
            | GetCurrentDevice device ->
                match Device.gettableProperties device.Exposes with
                | [] -> return Error "The device has no readable properties"
                | properties -> return! dispatcher.Ask<Result<unit, string>>(readCommand device properties, answerTimeout)
            | GetCurrentDeviceState _ -> return Error "The device did not report its configuration"
        with :? AskTimeoutException ->
            return Error "The device could not be reached"
    }

/// Server implementation of the remoting contract from Shared.
let create (shard: IActorRef) (dispatcher: IActorRef) : ISmartHomeApi =
    {
        getCurrentDeviceAndState =
            fun () ->
                async { return raise (NotImplementedException()) }
        refreshDeviceState = refreshDeviceState shard dispatcher >> Async.AwaitTask
    }

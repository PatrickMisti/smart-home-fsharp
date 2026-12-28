namespace Api.ActorSystem.Infrastructur

open System
open Serilog
open Api.Builder
open Shared.Zigbee.Domain
open Api.Builder.Utils.GeneralUtils
open Api.Mqtt.Parser.ZigbeeToDomainParser
open Api.Mqtt
open Api.Builder.Connectors
open Akka.Streams.Dsl
open Akka
open Akka.Streams
open Akka.FSharp
open Akka.Actor
open System.Threading.Tasks
open Api.ActorSystem.ShardRegion

module MqttTopic =
    [<Literal>]
    let BaseTopic = "zigbee2mqtt/"

    [<Literal>]
    let private AvailabilitySuffix = "/availability"

    let private commandSuffixes = [ "/set"; "/get" ]

    // Commands are requests to a device. Only the device itself reports its state.
    let private isCommand (topic: string) : bool = commandSuffixes |> List.exists topic.EndsWith

    let isAvailability (topic: string) : bool = topic.EndsWith AvailabilitySuffix

    /// Extracts the friendly name from a Zigbee2MQTT device topic.
    /// Returns an empty string for command, bridge or foreign topics, so FriendlyName.tryParse rejects them.
    let parseTopic (topic: string) : string =
        if not (topic.StartsWith BaseTopic) || isCommand topic then ""
        else
            let suffixLength = if isAvailability topic then AvailabilitySuffix.Length else 0
            let name = topic[BaseTopic.Length .. topic.Length - suffixLength - 1]
            if name.StartsWith "bridge/" then "" else name

[<AutoOpen>]
module private PipeBuilderUtils =
    let log = Log.ForContext("PipeBuilder", "PipeBuilder")

    [<Literal>]
    let Parallel = 6

    let parseState(payload: string) : Result<DeviceState,string> =
        result {
            match! toJson payload with
            | JsonObject state -> return! deviceState DateTimeOffset.UtcNow state
            | _ -> return! Error $"payload is invalid {payload}"
        }

    let parseAvailability (payload: string) : Result<BridgeConnection, string> =
        result {
            match! toJson payload with
            | JsonObject availability -> return! connection availability
            | JsonArray _ -> return! Error $"payload is invalid {payload}"
        }

    let parseDeviceMessage (message: Message) : Result<Messages.DeviceMsg, string> =
        if MqttTopic.isAvailability message.Topic then
            parseAvailability message.Payload |> Result.map Messages.Availability
        else
            parseState message.Payload |> Result.map Messages.DeviceState

    let parseDevice(payload: string) : Result<Device list, string> =
        result {
            match! toJson payload with
            | JsonArray device -> return! devices device
            | _ -> return! Error $"bridge/devices: expected array but got {payload}"
        }

    let stateToEnvelope (toAddress: FriendlyName -> IeeeAddress option)(message: Message): Messages.DeviceEnvelope =
        let envelope =
            result {
                let! name = message.Topic |> MqttTopic.parseTopic |> FriendlyName.tryParse
                let! deviceMessage = parseDeviceMessage message
                let address = toAddress name
                match address with
                | Some n ->
                    return {Messages.DeviceId = IeeeAddress.value n; Messages.Msg = deviceMessage}
                | _ -> return! Error "not found"
            }

        match envelope with
        | Ok env -> env
        | Error _ -> Messages.defaultDeviceEnvelope

    let parseToDeviceEnvelope (devices: Device list) : Messages.DeviceEnvelope list =
        devices
        |> List.map (fun x ->
            { DeviceId = IeeeAddress.value x.Address; Msg = Messages.Device x })

    let wireToParent (dispatcher: IActorRef) (devices: Device list): unit =
        devices
        |> List.map(fun device -> {Id = device.Address; Friendly = device.FriendlyName})
        |> (fun devices -> dispatcher <! Messages.DispatcherMsg.DevicesDiscovered devices)

    let unboxResultDeviceList(parsed: Result<Device list, string>): Device list seq =
        log.Debug "unbox result device list"
        match parsed with
        | Ok devices -> Seq.singleton devices
        | Error error ->
            log.Warning("Could not parse bridge device: {e}", error)
            Seq.empty

module PipeBuilder =
    let private buildSink(shard: IActorRef): Sink<Messages.DeviceEnvelope, Task<Done>> =
        Sink.ForEachAsync(
        Parallel,
        fun envelope ->
                    task {
                        try
                            let! _ = shard.Ask<Messages.DeviceMsg>(envelope, TimeSpan.FromSeconds 8.)
                            ()
                        with ex ->
                            log.Warning(ex, "Device {Id} did not answer", envelope.DeviceId)
                    })
    
    let buildPipeState(source: Source<Message,NotUsed>) (f: FriendlyName -> IeeeAddress option) (shard: IActorRef) (system: IMaterializer) =
        source
            .Select(stateToEnvelope f)
            .Where(fun x -> not(String.IsNullOrEmpty x.DeviceId))
            .RunWith(buildSink shard, system)

    let buildPipeDevice(source: Source<Message,NotUsed>) (dispatcher: IActorRef) (shard: IActorRef) (system: IMaterializer) : Task<Done> =
        source
            .Select(_.Payload >> parseDevice)
            .SelectMany(unboxResultDeviceList)
            .WireTap(wireToParent dispatcher)
            .SelectMany(parseToDeviceEnvelope >> Seq.ofList)
            .RunWith(buildSink shard, system)
 

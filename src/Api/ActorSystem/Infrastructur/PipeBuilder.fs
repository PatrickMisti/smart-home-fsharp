namespace Api.ActorSystem.Infrastructur

open System
open Serilog
open Api.Builder
open Shared.Zigbee.Domain
open Api.Builder.Utils.GeneralUtils
open Api.Mqtt.Parser.ZigbeeToDomainParser
open Api.Mqtt
open Api.ActorSystem.ShardRegion.DeviceActor
open Akka.Streams.Dsl
open Akka
open Akka.Streams
open Akka.Actor
open System.Threading.Tasks
open Api.ActorSystem.ShardRegion

module private MqttTopic =
    [<Literal>]
    let BaseTopic = "zigbee2mqtt/"

    let private commandSuffixes = [ "/set"; "/get"; "/availability" ]

    let private removeCommandSuffix (topic: string) : string =
        commandSuffixes
        |> List.tryFind topic.EndsWith
        |> Option.map (fun suffix -> topic[.. topic.Length - suffix.Length - 1])
        |> Option.defaultValue topic

    /// Extracts the friendly name from a Zigbee2MQTT device topic.
    /// Returns an empty string for bridge or foreign topics, so FriendlyName.tryParse rejects them.
    let parseTopic (topic: string) : string =
        if not (topic.StartsWith BaseTopic) then ""
        else
            let name = topic[BaseTopic.Length ..] |> removeCommandSuffix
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

    let parseDevice(payload: string) : Result<Device list, string> =
        result {
            match! toJson payload with
            | JsonArray device -> return! devices device
            | _ -> return! Error "bridge/devices: expected array"
        }

    let stateToEnvelope (toAddress: FriendlyName -> IeeeAddress option)(message: Message): DeviceEnvelope =
        let envelope =
            result {
                let! name = message.Topic |> MqttTopic.parseTopic |> FriendlyName.tryParse
                let! state = parseState message.Payload
                let address = toAddress name
                match address with
                | Some n ->
                    return {DeviceId = n.ToString(); Msg = DeviceState state}
                | _ -> return! Error "not found"
            }

        match envelope with
        | Ok env ->
            log.Information("stateToEnvelope {i}", env)
            env
        | Error _ ->
            log.Warning "envelope is null"
            DeviceActor.defaultDeviceEnvelope

    let parseToDeviceEnvelope (devices: Device list) : DeviceEnvelope list =
        devices
        |> List.map (fun x ->
            { DeviceId = x.Address.ToString(); Msg = DeviceMsg.Device x })

    let wireToParent (registerDevices: DeviceArc list -> unit) (devices: Device list): unit =
        devices
        |> List.map(fun device ->
            let i = {Id = device.Address; Friendly = device.FriendlyName}
            log.Information("DeviceArc is {i}", i)
            i)
        |> registerDevices

    let unboxResultDeviceList(parsed: Result<Device list, string>): Device list seq =
        match parsed with
        | Ok devices -> Seq.singleton devices
        | Error error ->
            log.Warning("Could not parse bridge device: {e}", error)
            Seq.empty

module PipeBuilder =
    let private buildSink(shard: IActorRef): Sink<DeviceEnvelope, Task<Done>> =
        Sink.ForEachAsync(
        Parallel,
        fun envelope ->
                    task {
                        try
                            let! _ = shard.Ask<DeviceMsg>(envelope, TimeSpan.FromSeconds 10.)
                            ()
                        with ex ->
                            log.Warning(ex, "Device {Id} did not answer", envelope.DeviceId)
                    })
    
    let buildPipeState(source: Source<Message,NotUsed>) (f: FriendlyName -> IeeeAddress option) (shard: IActorRef) (system: IMaterializer) =
        source
            .Select(stateToEnvelope f)
            .RunWith(buildSink shard, system)

    let buildPipeDevice(source: Source<Message,NotUsed>) (registerDevices: DeviceArc list -> unit) (shard: IActorRef) (system: IMaterializer) : Task<Done> =
        source
            .Select(_.Payload >> parseDevice)
            .SelectMany(unboxResultDeviceList)
            .WireTap(wireToParent registerDevices)
            .SelectMany(parseToDeviceEnvelope >> Seq.ofList)
            .RunWith(buildSink shard, system)
 

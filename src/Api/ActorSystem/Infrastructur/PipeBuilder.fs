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

    let parseTopic(topic: string) : string = 
    // todo get friendly name with split
        ""
    let stateToEnvelope (toAddress: FriendlyName -> IeeeAddress)(message: Message): DeviceEnvelope option =
        let envelope =
            result {
                let! name = message.Topic |> parseTopic |> FriendlyName.tryParse
                let! state = parseState message.Payload
                return {
                    DeviceId = (toAddress name).ToString()
                    Msg = DeviceState state
                }
            }
        match envelope with
        | Ok envelope -> Some envelope
        | Error _ -> None

    let parseToDeviceEnvelope (devices: Device list) : DeviceEnvelope list =
        devices
        |> List.map (fun x ->
            { DeviceId = x.Address.ToString(); Msg = DeviceMsg.Device x })

module PipeBuilder =
    let buildPipeState(source: Source<Message,NotUsed>) (f: FriendlyName -> IeeeAddress) (system: IMaterializer) =
        source
            .Select(stateToEnvelope f)
            .Where(_.IsSome)
            .Select(Option.get)
            .RunWith(
                Sink.ForEach(
                    fun x ->
                       printfn "Sending message to shard: %A" x), system)

    let buildPipeDevice(source: Source<Message,NotUsed>) (registerDevices: DeviceArc list -> unit) (shard: IActorRef) (system: IMaterializer) : Task<Done> =
        source
            .Select(_.Payload >> parseDevice)
            .SelectMany(fun parsed ->
                match parsed with
                | Ok devices -> Seq.singleton devices
                | Error error ->
                    log.Warning("Could not parse bridge device: {Error}", error)
                    Seq.empty)
            .WireTap(fun devices ->
                devices
                |> List.map (fun device -> { Id = device.Address; Friendly = device.FriendlyName})
                |> registerDevices)
            .SelectMany(parseToDeviceEnvelope >> Seq.ofList)
            .RunWith(
                Sink.ForEachAsync(
                    Parallel,
                    fun envelope ->
                        shard.Ask<DeviceMsg>(envelope, TimeSpan.FromSeconds 3.) :> Task),
                system
            )
 

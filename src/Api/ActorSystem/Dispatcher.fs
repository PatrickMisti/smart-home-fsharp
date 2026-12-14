namespace Api.ActorSystem

open Api.Mqtt
open Api.Stub
open Serilog
open Akka.Actor
open Akka.FSharp
open Microsoft.Extensions.Configuration
open System
open Akka.Streams
open Akka.Streams.Dsl
open Akka
open MQTTnet.Exceptions
open System.Threading.Tasks
open Api.Builder.Utils
open Api.Mqtt.Parser
open System.Text.Json
open Api.Builder


module MqttConnActor =
    let private log = Log.ForContext("SourceContext", "MqttConnActor")

    type MqttConnActorMsg = 
        | Connect
        | Connected of MqttConnection
        | ConnectFailed of exn
        | Publish of topic: string * payload: string
        | Subscribe of string

    let private connect (mqttAddress: MqttAddress): Async<MqttConnection> =
        if not mqttAddress.UseStab then StubConnector.connect
        else MqttConnector.connectWithAddress mqttAddress

    let create (address: MqttAddress) (system: Actor<MqttConnActorMsg>) =
        let startConnect() =
            async {
                match! connect address |> Async.Catch with
                | Choice1Of2 conn -> return Connected conn
                | Choice2Of2 ex -> return ConnectFailed ex
            }
            |!> system.Self

        let subscribeFor (asker: IActorRef) (client: MqttConnection) (topic: string) = 
            async { 
                let! source = client.Subscribe topic
                return source
            } |!> asker

        let retryLater() =
            system.Context.System.Scheduler.ScheduleTellOnce(
                TimeSpan.FromSeconds 5.0, system.Self, Connect, system.Self)

        let rec connecting () = actor {
            match! system.Receive() with
            | Connected conn -> 
                system.Defer(fun () -> conn.Dispose())
                system.UnstashAll()
                return! connected conn
            | ConnectFailed ex ->
                log.Warning(ex, "Connection failed, retrying in 5 seconds")
                retryLater()
                return! waiting ()
            | Publish _ 
            | Subscribe _  -> 
                system.Stash()
                return! connecting()
            | Connect -> return! connecting ()
        } 
        and waiting () = actor {
            match! system.Receive() with
            | Connect -> 
                startConnect()
                return! connecting ()
            | Publish _ 
            | Subscribe _ ->
                system.Stash()
                return! waiting ()
            | _ -> return! waiting ()
        }
        and connected(state: MqttConnection) = actor {
            match! system.Receive() with
            | Publish(topic, payload) -> 
                publish (state.Publish topic, payload) |>ignore
                return! connected state
            | Subscribe topic ->
                subscribeFor (system.Sender()) state topic
                return! connected state
            | _ -> return! connected state
        }
        
        startConnect()
        connecting ()

module PipeBuilder =
    open Shared.Zigbee.Domain
    open Api.Builder.Utils.GeneralUtils
    open Api.Mqtt.Parser.ZigbeeToDomainParser

    [<Literal>]
    let Parallel = 6

    let parseState(payload: string) : Result<DeviceState,string> =
        result {
            match! GeneralUtils.toJson payload with
            | JsonObject state -> return! deviceState DateTimeOffset.UtcNow state
            | _ -> return! Error $"payload is invalid {payload}"
        }

    let parseDevice(payload: string) : Result<Device list, string> =
        result {
            match! GeneralUtils.toJson payload with
            | JsonArray device -> return! devices device
            | _ -> return! Error "bridge/devices: expected array"
        }

    let parseTopic(topic: string) : string = 
    // todo get friendly name with split
        ""

    let sink<'T>(m: 'T) : Task = Task.CompletedTask

    let buildPipeState(source: Source<Message,NotUsed>) (f: FriendlyName -> IeeeAddress) (system: Actor) : unit =
        source
            .SelectAsync(
                Parallel, 
                fun x -> 
                    let p = parseState x.Payload
                    let idSearch = parseTopic >> FriendlyName.tryParse >> Result.map f
                    let id = idSearch x.Topic
                    // todo make DeviceEnvelope 
                    )
            .RunWith(Sink.ForEachAsync(Parallel,sink), system)

    let buildPipeDevice(source: Source<Message,NotUsed>)(system: Actor) =
        source
            .Select(_.Payload >> parseDevice)
        
module Dispatcher =
// todo let mutable with all DeviceArcs and add function to find all also add function to get all
    [<Literal>]
    let BridgeDevice = "zigbee2mqtt/bridge/devices"

    type DispatcherKey = class end
    type DispatcherMsg =
        | ConnectBridge of Result<Source<Message,NotUsed>, exn>
        | ConnectWildCard 
        | MqttDied

    type State = {
        MqttConn: IActorRef
        Devices: Set<string * string>
    }

    let private log = Log.ForContext("Dispatcher", "DispatcherActor")

    let mqttStrategy = Strategy.AllForOne(
        (fun ex ->
            match ex with
            | :? FormatException -> Directive.Resume
            | :? MqttCommunicationException -> Directive.Restart
            | _ -> Directive.Escalate),
        retries = 10,
        timeout = TimeSpan.FromMinutes 1.)

    let create (config: IConfiguration) (shard: IActorRef) (system: Actor<DispatcherMsg>) =
        let address = MqttConnector.loadMqttAddress config
        let createMqttConnection: IActorRef =
            let mqtt = spawnOpt system "mqtt" (MqttConnActor.create address) [SpawnOption.SupervisorStrategy mqttStrategy]
            system.WatchWith(mqtt, MqttDied) |> ignore
            mqtt

        let mqtt = createMqttConnection

        let bridgeDevices () = 
            async {
                let! source = 
                    mqtt.Ask<Source<Message,NotUsed>>(MqttConnActor.MqttConnActorMsg.Subscribe BridgeDevice, TimeSpan.FromSeconds 3.)
                    |> Async.Catch
                return ConnectBridge(GeneralUtils.ofChoice source)
            } 
            |!> system.Self

        
        let rec loop(state: State) = actor {
            match! system.Receive() with
            | ConnectBridge(Ok source) -> 
                mqtt !> // todo create source and make let mutable with fun pass to get deviceId from friendlyname
            | MqttDied -> 
                log.Warning "Mqtt broke down .. restart"
                system.Unwatch state.MqttConn |> ignore
                return! loop ({state with MqttConn = createMqttConnection})
        }

        bridgeDevices()

        loop({
            MqttConn = mqtt
            Devices = Set.empty
        })

        

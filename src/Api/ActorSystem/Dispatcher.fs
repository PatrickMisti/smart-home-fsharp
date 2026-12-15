namespace Api.ActorSystem

open Akka
open Akka.Streams
open Akka.FSharp
open Serilog
open Akka.Streams.Dsl
open Api.Mqtt
open Akka.Actor
open MQTTnet.Exceptions
open System
open Microsoft.Extensions.Configuration
open Api.ActorSystem.Infrastructur
open Api.Builder.Utils.GeneralUtils

[<AutoOpen>]
module private DispatcherUtils =
    let log = Log.ForContext("Dispatcher", "DispatcherActor")

    [<Literal>]
    let BridgeDevice = "zigbee2mqtt/bridge/devices"

    type State =
        {
            MqttConn: IActorRef
            Devices: Set<DeviceArc>
        }
        member this.Add(s: DeviceArc list) : State =
                {this with Devices = this.Devices + Set.ofList s}

    let mqttStrategy = Strategy.AllForOne(
        (fun ex ->
            match ex with
            | :? FormatException -> Directive.Resume
            | :? MqttCommunicationException -> Directive.Restart
            | _ -> Directive.Escalate),
        retries = 10,
        timeout = TimeSpan.FromMinutes 1.)


module Dispatcher =
    type DispatcherKey = class end
    type DispatcherMsg =
        | ConnectBridge of Result<Source<Message,NotUsed>, exn>
        | ConnectWildCard 
        | DevicesDiscovered of DeviceArc list
        | MqttDied

    let bridgeDevice (mqtt: IActorRef) (system: Actor<DispatcherMsg>) =
        async {
            let! source =
                mqtt.Ask<Source<Message, NotUsed>>(
                    MqttConnActor.MqttConnActorMsg.Subscribe BridgeDevice,
                    TimeSpan.FromSeconds 3.)
                |> Async.Catch
            return ConnectBridge(ofChoice source)
        }
        |!> system.Self

    let createMqttConn (system: Actor<DispatcherMsg>) (addr: MqttAddress): IActorRef =
        let mqtt = spawnOpt system "mqtt" (MqttConnActor.create addr) [SpawnOption.SupervisorStrategy mqttStrategy]
        system.WatchWith(mqtt, MqttDied) |> ignore
        mqtt

    let create (config: IConfiguration) (shard: IActorRef) (system: Actor<DispatcherMsg>) =
        let createConn = MqttConnector.loadMqttAddress >> createMqttConn system
        let createConnConfig = fun () -> config |> createConn
        let mqtt = createConnConfig()

        // Akka.Streams needs the real actor context, not the Akka.FSharp wrapper around it.
        let materializer = system.Context.Materializer()

        let rec loop(state: State) = actor {
            match! system.Receive() with
            | ConnectBridge(Ok source) ->
                PipeBuilder.buildPipeDevice source (fun devices -> system.Self <! DevicesDiscovered devices) shard materializer
                |> ignore
                return! loop state
            | ConnectBridge(Error error) ->
                log.Error(error, "Could not subscribe to {Topic}", BridgeDevice)
                return! loop state
            | DevicesDiscovered devices ->
                return! loop (state.Add devices)
            | ConnectWildCard ->
                return! loop state
            | MqttDied ->
                log.Warning "Mqtt broke down .. restart"
                system.Unwatch state.MqttConn |> ignore
                return! loop ({state with MqttConn = createConnConfig()})
        }

        system |> bridgeDevice mqtt

        loop({
            MqttConn = mqtt
            Devices = Set.empty
        })

        

namespace Api.ActorSystem

open Akka
open Akka.Streams
open Akka.FSharp
open Serilog
open Akka.Streams.Dsl
open Api.Mqtt
open Akka.Actor
open System.Threading.Tasks
open MQTTnet.Exceptions
open System
open Microsoft.Extensions.Configuration
open Api.ActorSystem.Infrastructur
open Api.Builder.Utils.GeneralUtils
open Shared.Zigbee
open Api.Builder.Messages
open Api.Builder.Connectors

[<AutoOpen>]
module private DispatcherUtils =
    let log = Log.ForContext("Dispatcher", "DispatcherActor")

    [<Literal>]
    let BridgeDevice = "zigbee2mqtt/bridge/devices"

    [<Literal>]
    let StateDevice = "zigbee2mqtt/#"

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
    
    let private bridgeDevice (mqtt: IActorRef) : Async<DispatcherMsg> =
        async {
            let! source =
                mqtt.Ask<Source<Message, NotUsed>>(
                    MqttConnActorMsg.Subscribe BridgeDevice,
                    TimeSpan.FromSeconds 3.)
                |> Async.Catch
            return ConnectBridge(ofChoice source)
        }

    let private stateDevice(mqtt: IActorRef): Async<DispatcherMsg> =
        async {
            let! source =
                mqtt.Ask<Source<Message, NotUsed>>(
                    MqttConnActorMsg.Subscribe StateDevice,
                    TimeSpan.FromSeconds 3.)
                 |> Async.Catch
            return ConnectWildCard(ofChoice source)
        }

    let private logFailure (topic: string) (stream: Task<Done>) : unit =
        task {
            try
                let! _ = stream
                ()
            with ex -> log.Error(ex, "Stream of {Topic} failed", topic)
        } |> ignore

    /// Every wildcard subscription makes the broker resend the retained device list.
    /// Subscribing again for a list without new devices would therefore never end.
    let hasNewDevices (known: Set<DeviceArc>) (discovered: DeviceArc list) : bool =
        discovered |> List.exists (known.Contains >> not)

    let private createMqttActor (system: Actor<DispatcherMsg>) (addr: MqttAddress): IActorRef =
        let mqtt =
            spawnOpt system "mqtt" (MqttConnActor.create addr)
                        [SpawnOption.SupervisorStrategy mqttStrategy]
        system.WatchWith(mqtt, MqttDied) |> ignore
        mqtt

    let private createConfig (config: IConfiguration) (system: Actor<DispatcherMsg>) : unit -> IActorRef =
        let createConn = MqttConnector.loadMqttAddress >> createMqttActor system
        fun () -> config |> createConn

    let create (config: IConfiguration) (shard: IActorRef) (system: Actor<DispatcherMsg>) =
        let genConf = system |> createConfig config
        let mat = system.Context.Materializer()

        let rec connecting(state: State) = actor {
            match! system.Receive() with
            | ConnectedClient ->
                bridgeDevice state.MqttConn |!> system.Self
                return! connected state
            | PublishCommand(topic, payload) ->
                state.MqttConn.Forward(MqttConnActorMsg.Publish(topic, payload))
                return! connecting state
            | _ -> return! connecting state
        }
        and connected(state: State) = actor {
            match! system.Receive() with
            | ConnectBridge(Ok source) ->
                PipeBuilder.buildPipeDevice source system.Self shard mat |> logFailure BridgeDevice
                return! connected state
            | ConnectBridge(Error error) ->
                log.Error(error, "Could not subscribe to {Topic}", BridgeDevice)
                return! connected state
            | DevicesDiscovered devices ->
                if hasNewDevices state.Devices devices then
                    stateDevice state.MqttConn |!> system.Self
                return! connected (state.Add devices)
            | ConnectWildCard(Ok source) ->
                let findIee(friendly): Domain.IeeeAddress option =
                    state.Devices
                    |> Seq.tryFind (fun x -> x.Friendly = friendly)
                    |> Option.map _.Id

                PipeBuilder.buildPipeState source findIee shard mat |> logFailure StateDevice
                return! connected state
            | PublishCommand(topic, payload) ->
                state.MqttConn.Forward(MqttConnActorMsg.Publish(topic, payload))
                return! connected state
            | MqttDied ->
                log.Warning "Mqtt broke down .. restart"
                system.Unwatch state.MqttConn |> ignore
                // The new connection has no subscriptions, so its first device list has to count as new.
                return! connecting { MqttConn = genConf(); Devices = Set.empty }
            | _ -> return! connected state
        }

        let mqtt = genConf()
        connecting({
            MqttConn = mqtt
            Devices = Set.empty
        })

        

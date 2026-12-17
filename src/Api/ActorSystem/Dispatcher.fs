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
open Shared.Zigbee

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
    type DispatcherMsg =
        | ConnectedClient
        | ConnectBridge of Result<Source<Message,NotUsed>, exn>
        | ConnectWildCard of Result<Source<Message, NotUsed>, exn>
        | DevicesDiscovered of DeviceArc list
        | MqttDied

    let private bridgeDevice (mqtt: IActorRef) : Async<DispatcherMsg> =
        async {
            let! source =
                mqtt.Ask<Source<Message, NotUsed>>(
                    MqttConnActor.MqttConnActorMsg.Subscribe BridgeDevice,
                    TimeSpan.FromSeconds 3.)
                |> Async.Catch
            return ConnectBridge(ofChoice source)
        }

    let private stateDevice(mqtt: IActorRef): Async<DispatcherMsg> =
        async {
            let! source =
                mqtt.Ask<Source<Message, NotUsed>>(
                    MqttConnActor.MqttConnActorMsg.Subscribe StateDevice,
                    TimeSpan.FromSeconds 3.)
                 |> Async.Catch
            return ConnectWildCard(ofChoice source)
        }

    let private createMqttActor (system: Actor<DispatcherMsg>)
                       (notify: MqttConnActor.MqttConnActorMsg -> unit)
                       (addr: MqttAddress): IActorRef =
        let mqtt =
            spawnOpt system "mqtt" (MqttConnActor.create addr notify)
                        [SpawnOption.SupervisorStrategy mqttStrategy]
        system.WatchWith(mqtt, MqttDied) |> ignore
        mqtt

    let private childMsg(system: Actor<DispatcherMsg>) (msg: MqttConnActor.MqttConnActorMsg): unit =
        match msg with
        | MqttConnActor.MqttConnActorMsg.Connected _ -> system.Self <! ConnectedClient 
        | _ -> ()

    let private createConfig (config: IConfiguration) (system: Actor<DispatcherMsg>) : unit -> IActorRef =
        let createConn = MqttConnector.loadMqttAddress >> createMqttActor system (childMsg system)
        fun () -> config |> createConn

    let private archiveDevices (system: Actor<DispatcherMsg>)(devices: DeviceArc list): unit =
        system.Self <! DevicesDiscovered devices

    let create (config: IConfiguration) (shard: IActorRef) (system: Actor<DispatcherMsg>) =
        let genConf = system |> createConfig config
        let mat = system.Context.Materializer()

        let rec connecting(state: State) = actor {
            match! system.Receive() with
            | ConnectedClient ->
                bridgeDevice state.MqttConn |!> system.Self
                return! connected state
            | _ -> return! connecting state
        }
        and connected(state: State) = actor {
            match! system.Receive() with
            | ConnectBridge(Ok source) ->
                PipeBuilder.buildPipeDevice source (archiveDevices system) shard mat |> ignore
                return! connected state
            | ConnectBridge(Error error) ->
                log.Error(error, "Could not subscribe to {Topic}", BridgeDevice)
                return! connected state
            | DevicesDiscovered devices ->
                stateDevice state.MqttConn |!> system.Self
                return! connected (state.Add devices)
            | ConnectWildCard(Ok source) ->
                log.Information("Wildcard is connected {s}", state)
                let findIee(friendly): Domain.IeeeAddress option =
                    log.Information("findIee with friendlyname {f}", friendly.ToString())
                    state.Devices
                    |> Seq.tryFind (fun x -> x.Friendly = friendly)
                    |> Option.map _.Id

                PipeBuilder.buildPipeState source findIee shard mat |> ignore
                return! connected state
            | MqttDied ->
                log.Warning "Mqtt broke down .. restart"
                system.Unwatch state.MqttConn |> ignore
                return! connecting ({state with MqttConn = genConf()})
            | _ -> return! connected state
        }

        let mqtt = genConf()
        connecting({
            MqttConn = mqtt
            Devices = Set.empty
        })

        

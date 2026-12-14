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
        
module Dispatcher =
    type DispatcherKey = class end
    type DispatcherMsg =
        | MqttDied

    type State = {
        MqttConn: IActorRef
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

    let createDispatcher (config: IConfiguration) (system: Actor<DispatcherMsg>) =
        let address = MqttConnector.loadMqttAddress config
        let createMqttConnection: IActorRef =
            let mqtt = spawnOpt system "mqtt" (MqttConnActor.create address) [SpawnOption.SupervisorStrategy mqttStrategy]
            system.WatchWith(mqtt, MqttDied) |> ignore
            mqtt

        let rec loop(state: State) = actor {
            match! system.Receive() with
            | MqttDied -> 
                log.Warning "Mqtt broke down .. restart"
                system.Unwatch state.MqttConn |> ignore
                return! loop ({
                    MqttConn = createMqttConnection
                })
        }

        loop({
            MqttConn = createMqttConnection
        })

        

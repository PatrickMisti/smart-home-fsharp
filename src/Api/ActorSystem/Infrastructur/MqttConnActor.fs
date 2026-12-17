namespace Api.ActorSystem.Infrastructur

open Serilog
open Akka
open Akka.Actor
open Api.Mqtt
open Api.Stub
open Akka.FSharp
open System
open System.Threading
open Akka.Streams.Actors

module MqttConnActor =
    let private log = Log.ForContext("SourceContext", "MqttConnActor")

    type MqttConnActorMsg = 
        | Connect
        | Connected of MqttConnection
        | ConnectFailed of exn
        | Publish of topic: string * payload: string
        | Subscribe of string

    let private connect (mqttAddress: MqttAddress) (cts: CancellationToken): Async<MqttConnection> =
        if mqttAddress.UseStab then StubConnector.connect
        else MqttConnector.connectWithAddress mqttAddress cts

    let create (address: MqttAddress) (notify: MqttConnActorMsg -> unit) (system: Actor<MqttConnActorMsg>) =
        let cts = new CancellationTokenSource()
        let startConnect() =
            async {
                match! connect address cts.Token |> Async.Catch with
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
            | Connected(conn) as i -> 
                system.Defer(fun () -> conn.Dispose())
                system.UnstashAll()
                notify i
                system.Context.Parent <! conn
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



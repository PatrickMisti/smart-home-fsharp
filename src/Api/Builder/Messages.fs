namespace Api.Builder

open Shared.Zigbee.Domain
open Akka.Streams.Dsl
open Akka
open Akka.Actor
open Api.Builder.Utils.GeneralUtils
open Akka.Persistence.Query

module Connectors =
    type Message = {Topic: string; Payload: string}

    type MqttConnection = {
        Publish: string -> string -> Async<unit>
        Subscribe: string -> Async<Source<Message, NotUsed>>
        Dispose: unit -> unit
    }

    [<CLIMutable>]
    type MqttAddress = {
        Host: string 
        Port: int
        UseStab: bool
    }


module Messages =
    open Connectors

    type DeviceMsg =
    | DeviceState of DeviceState
    | Availability of BridgeConnection
    | Device of Device
    | RequestCurrentDeviceAndState
    | DeviceRegistered
    | Ack
    | None

    type DeviceEnvelope = {
        DeviceId: string
        Msg: DeviceMsg
    }

    let defaultDeviceEnvelope = {DeviceId= ""; Msg = None}

    type MqttConnActorMsg = 
        | Connect
        | Connected of MqttConnection
        | ConnectFailed of exn
        | Publish of topic: string * payload: string
        | Subscribe of string

    type DispatcherMsg =
        | ConnectedClient
        | ConnectBridge of Result<Source<Message,NotUsed>, exn>
        | ConnectWildCard of Result<Source<Message, NotUsed>, exn>
        | DevicesDiscovered of DeviceArc list
        | PublishCommand of topic: string * payload: string
        | MqttDied

    type RuleEnvelope = {
        RuleId: string
        Msg: string
    }


    type DeviceOverviewMsg =
    | SubscribeDevices of subscriber: IActorRef

    type RequestMsg =
    | GetCurrentDevice of Device
    | GetCurrentDeviceState of DeviceState
    | GetCurrentDeviceAndState of Device * DeviceState


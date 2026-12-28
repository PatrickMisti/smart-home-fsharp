module Api.Tests.Mock.FakeMqttClient

open System
open System.Reflection
open System.Threading.Tasks
open MQTTnet
open MQTTnet.Packets

type private MessageHandler = Func<MqttApplicationMessageReceivedEventArgs, Task>

/// Implements only the members a subscription uses, because IMqttClient is large.
type MqttClientProxy() =
    inherit DispatchProxy()

    let mutable handlers: MessageHandler list = []

    member val OnSubscribe: MqttClientProxy -> unit = ignore with get, set

    /// Like the real client, messages are lost when no handler is registered.
    member _.Deliver(topic: string, payload: string) : unit =
        let message = MqttApplicationMessageBuilder().WithTopic(topic).WithPayload(payload).Build()
        for handler in handlers do
            handler.Invoke(MqttApplicationMessageReceivedEventArgs("fake", message, MqttPublishPacket(), null)) |> ignore

    override this.Invoke(method, args) =
        match method, args with
        | NonNull method, NonNull args ->
            match method.Name with
            | "add_ApplicationMessageReceivedAsync" ->
                handlers <- handlers @ [ unbox<MessageHandler> args[0] ]
                null
            | "remove_ApplicationMessageReceivedAsync" ->
                let removed = unbox<MessageHandler> args[0]
                handlers <- handlers |> List.filter (fun handler -> handler <> removed)
                null
            | "SubscribeAsync" ->
                this.OnSubscribe this
                Task.FromResult(MqttClientSubscribeResult(0us, [], "", []))
            | name -> raise (NotSupportedException name)
        | _ -> null

/// The callback runs while the client subscribes, which is when a broker sends retained messages.
let create (onSubscribe: MqttClientProxy -> unit) : IMqttClient =
    let client = DispatchProxy.Create<IMqttClient, MqttClientProxy>()
    (box client :?> MqttClientProxy).OnSubscribe <- onSubscribe
    client

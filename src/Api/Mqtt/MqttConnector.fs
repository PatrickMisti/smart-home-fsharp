namespace Api.Mqtt

open MQTTnet
open Serilog
open System
open System.Threading.Tasks

type Message = {Topic: string; Payload: string}

type MqttConnection = {
    Publish: string -> string -> Async<unit>
    Subscribe: string -> Async<IObservable<Message>>
    Dispose: unit -> unit
}

module MqttConnector = 
    
    let private log = Log.ForContext("SourceContext", "MqttConnection")
    
    let connect (host: string) (port: int) : Async<MqttConnection> = async {
        let client = MqttClientFactory().CreateMqttClient()
        let incoming = Event<Message>()

        client.add_ApplicationMessageReceivedAsync(
            Func<_, _>(fun args -> 
                incoming.Trigger 
                    {
                        Topic = args.ApplicationMessage.Topic
                        Payload = args.ApplicationMessage.ConvertPayloadToString()
                    }
                Task.CompletedTask)
         )

        log.Information "Connecting to mqtt borker ..."
        let options = MqttClientOptionsBuilder().WithTcpServer(host, port).Build()

        do! client.ConnectAsync(options)
            |> Async.AwaitTask
            |> Async.Ignore

        log.Information "Connected to mqtt broker"

        return {
            Publish = fun topic payload -> client.PublishStringAsync(topic, payload) |> Async.AwaitTask |> Async.Ignore
            Subscribe = fun topic -> async {
                let! _ = client.SubscribeAsync(topic) |> Async.AwaitTask |> Async.Ignore
                return incoming.Publish |> Observable.filter(fun m -> m.Topic = topic)
            }
            Dispose = fun () -> client.Dispose()
        }
    
    }

    


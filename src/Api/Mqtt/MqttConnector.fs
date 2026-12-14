namespace Api.Mqtt

open MQTTnet
open Serilog
open System
open System.Threading.Tasks
open Akka.Streams.Dsl
open Akka.Streams
open Akka
open Microsoft.Extensions.Configuration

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


module MqttConnector = 
    let private BufferSize = 256
    let private OverflowSty = OverflowStrategy.Backpressure
    
    let private log = Log.ForContext("SourceContext", "MqttConnection")

    let private toMessage(event: MqttApplicationMessageReceivedEventArgs): Message =
        {Topic = event.ApplicationMessage.Topic; 
         Payload = event.ApplicationMessage.ConvertPayloadToString()}

    let private combineQueueToMqtt(client: IMqttClient)(m: ISourceQueueWithComplete<Message>): NotUsed =
        let handler = 
            Func<MqttApplicationMessageReceivedEventArgs, Task>(
                fun x -> m.OfferAsync(toMessage x) :> Task)

        client.add_ApplicationMessageReceivedAsync(handler)

        task {
            try 
                do! m.WatchCompletionAsync()
            finally
                client.remove_ApplicationMessageReceivedAsync handler
        } |> ignore

        NotUsed.Instance

    
    let connect (host: string) (port: int) : Async<MqttConnection> = async {
        let client = MqttClientFactory().CreateMqttClient()
        let incoming = Event<Message>()
        let source = 
            Source
                .Queue<Message>(BufferSize, OverflowSty)
                .MapMaterializedValue(fun x -> x |> combineQueueToMqtt client)


        log.Information "Connecting to mqtt borker ..."
        let options = MqttClientOptionsBuilder().WithTcpServer(host, port).Build()

        do! client.ConnectAsync(options)
            |> Async.AwaitTask
            |> Async.Ignore

        log.Information "Connected to mqtt broker"

        return {
            Publish = fun topic payload -> client.PublishStringAsync(topic, payload) |> Async.AwaitTask |> Async.Ignore
            Subscribe = fun topic -> async {
                    let! subscription = client.SubscribeAsync topic |> Async.AwaitTask
                    // Todo: maybe with result when error 
                    return source
                }
            Dispose = fun () -> client.Dispose()
        }
    }

    let connectWithAddress(mqttAddress: MqttAddress) : Async<MqttConnection> =
        connect mqttAddress.Host mqttAddress.Port
    
    let loadMqttAddress(mng: IConfiguration): MqttAddress =
        match mng.GetSection("MqttConnection").Get<MqttAddress>() with
        | NonNull address -> address
        | _ -> failwith "Connection is not possible bc off config in appsettings"


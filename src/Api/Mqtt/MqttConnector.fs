namespace Api.Mqtt

open MQTTnet
open Serilog
open System
open System.Threading.Tasks
open Akka.Streams.Dsl
open Akka.Streams
open Akka
open Microsoft.Extensions.Configuration
open Api.Builder.Utils
open System.Threading
open Api.Builder.Connectors

module MqttConnector = 
    let private BufferSize = 256
    let private OverflowSty = OverflowStrategy.Backpressure
    
    let private log = Log.ForContext("SourceContext", "MqttConnection")

    let private toMessage(event: MqttApplicationMessageReceivedEventArgs): Message =
        {Topic = event.ApplicationMessage.Topic; 
         Payload = event.ApplicationMessage.ConvertPayloadToString()}

    let private matchesTopic (topicFilter: string) (event: MqttApplicationMessageReceivedEventArgs) : bool =
        MqttTopicFilterComparer.Compare(event.ApplicationMessage.Topic, topicFilter) = MqttTopicFilterCompareResult.IsMatch

    let private combineQueueToMqtt (client: IMqttClient) (topicFilter: string) (m: ISourceQueueWithComplete<Message>) : unit =
        let handler = 
            Func<MqttApplicationMessageReceivedEventArgs, Task>(
                fun x ->
                    if matchesTopic topicFilter x then m.OfferAsync(toMessage x) :> Task
                    else Task.CompletedTask)

        client.add_ApplicationMessageReceivedAsync(handler)

        task {
            try 
                do! m.WatchCompletionAsync()
            finally
                client.remove_ApplicationMessageReceivedAsync handler
        } |> ignore

    /// Subscribes when the source is materialized. The queue has to listen first, because the broker
    /// sends retained messages right after the subscription. A failed subscription fails the stream.
    let subscribe (client: IMqttClient) (topicFilter: string) : Source<Message, NotUsed> =
        Source
            .Queue<Message>(BufferSize, OverflowSty)
            .MapMaterializedValue(fun queue ->
                combineQueueToMqtt client topicFilter queue

                task {
                    try
                        let! _ = client.SubscribeAsync topicFilter
                        ()
                    with ex -> queue.Fail ex
                } |> ignore

                NotUsed.Instance)

    let connect (host: string) (port: int) (cts: CancellationToken) : Async<MqttConnection> = async {
        let client = MqttClientFactory().CreateMqttClient()

        log.Information "Connecting to mqtt borker ..."
        let options = MqttClientOptionsBuilder().WithTcpServer(host, port).Build()

        let! res = client.ConnectAsync(options, cts)
                |> Async.AwaitTask
                //|> Async.Ignore

        // todo connection broke

        log.Information "Connected to mqtt broker"

        return {
            Publish = fun topic payload ->
                log.Information("Mqtt publish topic: {t} with payload: {p}", topic, payload)
                client.PublishStringAsync(topic, payload) |> Async.AwaitTask |> Async.Ignore
            Subscribe = fun topic -> async {
                    log.Information("Mqtt subscribe to topic {o}", topic)
                    return subscribe client topic
                }
            Dispose = fun () -> client.Dispose()
        }
    }

    let connectWithAddress(mqttAddress: MqttAddress) (cts: CancellationToken) : Async<MqttConnection> =
        connect mqttAddress.Host mqttAddress.Port cts
    
    let loadMqttAddress(mng: IConfiguration): MqttAddress = 
        mng |> ConfigUtils.loadFromAppsettings<MqttAddress> "MqttConnection"


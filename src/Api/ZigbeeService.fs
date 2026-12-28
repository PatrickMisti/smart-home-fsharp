namespace Api

open System.Threading
open System.Threading.Tasks
open Microsoft.Extensions.Hosting
open Serilog
open Microsoft.Extensions.DependencyInjection
open System.Configuration
open Api.Builder
open Microsoft.Extensions.Configuration
open Api.Mqtt
open Api.Builder.Connectors
open Api.Stub
open Akka.Streams.Dsl
open Akka.Actor

module ZigbeeServiceUtils =
    let log = Log.ForContext("SourceContext", "ZigbeeService")
    
    let connect(address: MqttAddress): Async<MqttConnection> =
        log.Information( "address usestab is {Topic}", address.UseStab)
        let cts = new CancellationTokenRegistration()
        if not address.UseStab then
            MqttConnector.connect address.Host address.Port cts.Token
        else
            StubConnector.connect

module ZigbeeService =
    open ZigbeeServiceUtils

    type ZigbeeService(configuration: IConfiguration, actorSystem: ActorSystem) =
        inherit BackgroundService()

        override _.ExecuteAsync(stoppingToken: CancellationToken) : Task =
            task {
                log.Information("ZigbeeService started")
                let! connection = 
                    MqttConnector.loadMqttAddress(configuration) 
                    |> connect

                let! messages = connection.Subscribe StubConnector.ShellyTopic

                use _ = messages
                            .Where(fun x -> x.Topic.Contains "zigbee2mqtt/#")
                            .RunForeach((fun x -> log.Information("{Topic}: {Palyoad}",x.Topic, x.Payload)), actorSystem)

                try 
                    do! Task.Delay(Timeout.Infinite, stoppingToken)
                finally
                    connection.Dispose()
            }

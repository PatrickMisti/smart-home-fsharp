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
open Api.Stub
open Akka.Streams.Dsl
open Akka.Actor

module ZigbeeServiceUtils =
    let log = Log.ForContext("SourceContext", "ZigbeeService")

    [<CLIMutable>]
    type MqttAddress = {
        Host: string 
        Port: int
        UseStab: bool
    }

    let loadMqttAddress(mng: IConfiguration): MqttAddress =
        match mng.GetSection("MqttConnection").Get<MqttAddress>() with
        | NonNull address -> address
        | _ -> failwith "Connection is not possible bc off config in appsettings"

    let connect(address: MqttAddress): Async<MqttConnection> =
        if address.UseStab then
            MqttConnector.connect address.Host address.Port
        else
            StubService.connect

module ZigbeeService =
    open ZigbeeServiceUtils

    type ZigbeeService(configuration: IConfiguration, actorSystem: ActorSystem) =
        inherit BackgroundService()

        override _.ExecuteAsync(stoppingToken: CancellationToken) : Task =
            task {
                log.Information("ZigbeeService started")
                let! connection = 
                    loadMqttAddress(configuration) 
                    |> connect

                let! messages = connection.Subscribe StubService.ShellyTopic

                use _ = messages
                            .Where(fun x -> x.Topic.Contains "zigbee2mqtt/#")
                            .RunForeach((fun x -> log.Information("{Topic}: {Palyoad}",x.Topic, x.Payload)), actorSystem)

                try 
                    do! Task.Delay(Timeout.Infinite, stoppingToken)
                finally
                    connection.Dispose()
            }
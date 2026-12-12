module Api.ZigbeeService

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
    match address.UseStab with
    | true -> MqttConnector.connect address.Host address.Port
    | false -> StubService.connect

type ZigbeeService(configuration: IConfiguration) =
    inherit BackgroundService()

    override _.ExecuteAsync(stoppingToken: CancellationToken) : Task =
        task {
            log.Information("ZigbeeService started")
            let! connection = 
                loadMqttAddress(configuration) 
                |> connect

            let! messages = connection.Subscribe StubService.ShellyTopic
            use _ = messages.Subscribe(fun m -> 
                                            log.Information("{Topic}: {Payload}", m.Topic, m.Payload))
            try 
                do! Task.Delay(Timeout.Infinite, stoppingToken)
            finally
                connection.Dispose()
        }
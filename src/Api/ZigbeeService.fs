module Api.ZigbeeService

open System.Threading
open System.Threading.Tasks
open Microsoft.Extensions.Hosting
open Serilog

let log = Log.ForContext("SourceContext", "ZigbeeService")

type ZigbeeService() =
    inherit BackgroundService()

    override _.ExecuteAsync(stoppingToken: CancellationToken) : Task =
        log.Information("ZigbeeService started")
        task {
            while not stoppingToken.IsCancellationRequested do
                do! Task.Delay(1000, stoppingToken)
        }
        Task.CompletedTask
module Api.Publisher.DeviceStream

open Akka
open Akka.Actor
open Akka.Hosting
open Akka.Streams
open Akka.Streams.Dsl
open Api.ActorSystem
open Api.Builder
open Fable.Remoting.Json
open Giraffe
open Microsoft.AspNetCore.Http
open Microsoft.Extensions.Hosting
open Newtonsoft.Json
open Shared.Zigbee.Domain

// Large enough for the initial burst that contains every known device.
[<Literal>]
let private BufferSize = 1024

let private converter = FableJsonConverter()

let private deviceWithState (message: Messages.RequestMsg) : (Device * DeviceState) list =
    match message with
    | Messages.GetCurrentDeviceAndState(device, state) -> [ device, state ]
    | Messages.GetCurrentDevice _
    | Messages.GetCurrentDeviceState _ -> []

/// Emits every known device and then each change. A slow consumer loses the oldest changes first.
let source (overview: IActorRef) : Source<Device * DeviceState, NotUsed> =
    Source
        .ActorRef<Messages.RequestMsg>(BufferSize, OverflowStrategy.DropHead)
        .MapMaterializedValue(fun subscriber ->
            overview.Tell(Messages.SubscribeDevices subscriber, ActorRefs.NoSender)
            NotUsed.Instance)
        .SelectMany(deviceWithState >> Seq.ofList)

/// Uses the Fable.Remoting JSON format, so the browser can decode the shared types.
let toServerSentEvent (change: Device * DeviceState) : string =
    $"data: {JsonConvert.SerializeObject(change, converter)}\n\n"

let handler: HttpHandler =
    fun _ ctx -> task {
        let overview = ctx.GetService<ActorRegistry>().Get<DeviceOverviewActor.DeviceOverviewKey>()
        let materializer = ctx.GetService<ActorSystem>().Materializer()
        let lifetime = ctx.GetService<IHostApplicationLifetime>()

        let send change = task {
            do! ctx.Response.WriteAsync(toServerSentEvent change)
            do! ctx.Response.Body.FlushAsync()
            return change
        }

        ctx.SetContentType "text/event-stream"
        ctx.SetHttpHeader("Cache-Control", "no-cache")
        // Without this the browser reports the connection as open only after the first change.
        do! ctx.Response.Body.FlushAsync()

        // Open streams would otherwise delay the server shutdown until its timeout.
        let! _ =
            (source overview)
                .Via(ctx.RequestAborted.AsFlow(cancelGracefully = true))
                .Via(lifetime.ApplicationStopping.AsFlow(cancelGracefully = true))
                .SelectAsync(1, send)
                .RunWith(Sink.Ignore(), materializer)

        return Some ctx
    }

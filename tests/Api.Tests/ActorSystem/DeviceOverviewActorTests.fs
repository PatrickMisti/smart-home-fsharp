module Api.Tests.ActorSystem.DeviceOverviewActorTests

open System
open Akka.Actor
open Akka.Cluster.Tools.PublishSubscribe
open Akka.FSharp
open Akka.TestKit.Xunit
open Api.ActorSystem
open Api.ActorSystem.ShardRegion
open Api.Builder.Messages
open Api.Builder.Utils
open Api.Tests.ActorSystem
open Shared.Zigbee.Domain
open Xunit

let private firstReport = DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero)

let private reportOf (device: Device) (state: string) (receivedAt: DateTimeOffset) : RequestMsg =
    GetCurrentDeviceAndState(device, { Values = Map [ "state", TextValue state ]; ReceivedAt = receivedAt; Availability = Option.None })

type DeviceOverviewActorTests() =
    inherit TestKit()

    let lamp = TestData.devices[0]
    let sensor = TestData.devices[1]

    member private this.SpawnOverview() : IActorRef =
        spawn this.Sys "overview" (DeviceOverviewActor.create (this.CreateTestProbe().Ref))

    [<Fact>]
    member this.``Overview listens to the states of all devices``() =
        let mediator = this.CreateTestProbe()

        spawn this.Sys "overview" (DeviceOverviewActor.create mediator.Ref) |> ignore

        Assert.Equal(Topics.allDeviceStates, mediator.ExpectMsg<Subscribe>().Topic)

    [<Fact>]
    member this.``New subscriber first receives every known device``() =
        let overview = this.SpawnOverview()
        let reports = [ reportOf lamp "ON" firstReport; reportOf sensor "OFF" firstReport ]
        for report in reports do
            overview <! report

        overview <! SubscribeDevices this.TestActor

        let received = [ this.ExpectMsg<RequestMsg>(); this.ExpectMsg<RequestMsg>() ]
        for report in reports do
            Assert.Contains(report, received)

    [<Fact>]
    member this.``Subscriber receives later changes``() =
        let overview = this.SpawnOverview()
        overview <! SubscribeDevices this.TestActor

        overview <! reportOf lamp "ON" firstReport

        this.ExpectMsg(reportOf lamp "ON" firstReport) |> ignore

    [<Fact>]
    member this.``Known state and availability survive a restarted device actor``() =
        let overview = this.SpawnOverview()
        let known = { Values = Map [ "state", TextValue "ON" ]; ReceivedAt = firstReport; Availability = Some Online }
        overview <! GetCurrentDeviceAndState(lamp, known)
        overview <! GetCurrentDeviceAndState(lamp, defaultDeviceState)

        overview <! SubscribeDevices this.TestActor

        this.ExpectMsg(GetCurrentDeviceAndState(lamp, known)) |> ignore

    [<Fact>]
    member this.``Older state does not replace the known state``() =
        let overview = this.SpawnOverview()
        overview <! reportOf lamp "ON" firstReport
        overview <! reportOf lamp "OFF" (firstReport.AddMinutes -1.0)

        overview <! SubscribeDevices this.TestActor

        this.ExpectMsg(reportOf lamp "ON" firstReport) |> ignore

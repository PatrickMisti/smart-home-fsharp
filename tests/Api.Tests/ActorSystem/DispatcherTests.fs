module Api.Tests.ActorSystem.DispatcherTests

open Akka.Actor
open Akka.FSharp
open Akka.TestKit.Xunit
open Xunit
open Api.ActorSystem
open Api.Tests.ActorSystem

type DispatcherTests() =
    inherit TestKit()

    [<Fact>]
    member this.``Dispatcher sends every bridge device to the shard region on start``() =
        let shard = this.CreateTestProbe()

        spawn this.Sys "dispatcher" (Dispatcher.create TestData.stubMqttConfiguration shard.Ref) |> ignore

        let envelopes = TestData.confirmDevices shard TestData.stubDevices
        Assert.Equal<Set<string>>(TestData.idsOf TestData.stubDevices, envelopes |> List.map _.DeviceId |> Set.ofList)

    [<Fact>]
    member this.``Dispatcher starts a new mqtt connection when the old one dies``() =
        let shard = this.CreateTestProbe()
        let dispatcher = spawn this.Sys "dispatcher" (Dispatcher.create TestData.stubMqttConfiguration shard.Ref)
        TestData.confirmDevices shard TestData.stubDevices |> ignore
        let mqttPath = dispatcher.Path / "mqtt"
        let oldMqtt = this.Sys.ActorSelection(mqttPath).ResolveOne(this.RemainingOrDefault).Result
        this.Watch oldMqtt |> ignore

        oldMqtt.Tell PoisonPill.Instance
        this.ExpectTerminated oldMqtt |> ignore

        this.AwaitAssert(fun () ->
            let newMqtt = this.Sys.ActorSelection(mqttPath).ResolveOne(this.RemainingOrDefault).Result
            Assert.NotEqual(oldMqtt, newMqtt))

module Api.Tests.ActorSystem.DeviceActorTests

open Akka.FSharp
open Akka.TestKit.Xunit
open Xunit
open Api.ActorSystem.ShardRegion.DeviceActor
open Api.Builder.Messages
open Api.Tests.ActorSystem

type DeviceActorTests() =
    inherit TestKit()

    [<Fact>]
    member this.``Device message is confirmed with DeviceRegistered``() =
        let device = spawn this.Sys "device" (create "kitchen-lamp" (this.CreateTestProbe().Ref))

        device.Tell(Device TestData.devices.Head, this.TestActor)

        this.ExpectMsg DeviceRegistered |> ignore

    [<Fact>]
    member this.``Messages other than Device get no reply``() =
        let device = spawn this.Sys "device" (create "kitchen-lamp" (this.CreateTestProbe().Ref))
        let otherSender = this.CreateTestProbe()

        device.Tell(DeviceRegistered, otherSender)
        device.Tell(Device TestData.devices.Head, this.TestActor)

        // The actor handles its mailbox in order, so once the Device reply is here
        // any reply to the first message would already be queued at otherSender.
        this.ExpectMsg DeviceRegistered |> ignore
        otherSender.ExpectNoMsg(System.TimeSpan.Zero)

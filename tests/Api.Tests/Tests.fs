module Api.Tests.Tests

open Xunit
open Api

[<Fact>]
let ``getDevices returns the lamp and the bathroom sensor`` () =
    let devices = (SmartHomeApi.create ()).getDevices () |> Async.RunSynchronously

    Assert.Equal<string list>([ "lamp-1"; "sensor-1" ], devices |> List.map _.Id)

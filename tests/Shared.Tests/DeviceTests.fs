module Shared.Tests.DeviceTests

open Shared.Zigbee.Domain
open Xunit

let private exposeOf (property: string) (kind: ExposeKind) : Expose =
    { Meta =
        { Name = property
          Property = property
          Label = property
          Description = ""
          Category = None
          Access = Access.ofFlags 1
          Endpoint = None }
      Kind = kind }

let private withAccess (flags: int) (expose: Expose) : Expose =
    { expose with Meta = { expose.Meta with Access = Access.ofFlags flags } }

[<Fact>]
let ``Gettable properties skip published only values and features of composites`` () =
    let gettable property kind = exposeOf property kind |> withAccess 5
    let switch = exposeOf "" (Switch [ gettable "state" FreeText ])
    let color = gettable "color" (Composite [ gettable "x" FreeText ])
    let battery = exposeOf "battery" FreeText

    Assert.Equal<string list>([ "state"; "color" ], Device.gettableProperties [ switch; color; battery ])

[<Fact>]
let ``All exposes include those nested in switches and composites`` () =
    let state = exposeOf "state" FreeText
    let color = exposeOf "color" FreeText
    let switch = exposeOf "" (Switch [ state ])
    let composite = exposeOf "light" (Composite [ switch; color ])

    Assert.Equal<Expose list>([ composite; switch; state; color ], Device.allExposes [ composite ])

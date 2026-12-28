module UI.Main

open Elmish
open Elmish.React
open UI.Pages
#if DEBUG
open Elmish.HMR
#endif

Program.mkProgram DevicesPage.init DevicesPage.update DevicesPage.view
|> Program.withSubscription DevicesPage.subscribe
#if DEBUG
|> Program.withConsoleTrace
#endif
|> Program.withReactSynchronous "app"
|> Program.run

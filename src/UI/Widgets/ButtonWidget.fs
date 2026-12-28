module UI.Widgets.ButtonWidget

open Feliz

let buttonWidget (text: string) (isDisabled: bool) (onClick: unit -> unit) : ReactElement =
    Html.button [
        prop.className "button"
        prop.type'.button
        prop.disabled isDisabled
        prop.text text
        prop.onClick (fun _ -> onClick ())
    ]

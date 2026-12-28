module UI.Widgets.PropertyWidget

open Feliz

let propertyWidget (label: string) (value: string) : ReactElement =
    Html.div [
        prop.className "property"
        prop.children [
            Html.dt [ prop.text label ]
            Html.dd [ prop.text value ]
        ]
    ]

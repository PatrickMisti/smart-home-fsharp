module UI.Widgets.BadgeWidget

open Feliz

type BadgeTone =
    | Neutral
    | Positive
    | Warning

let private toneClass (tone: BadgeTone) : string =
    match tone with
    | Neutral -> "badge-neutral"
    | Positive -> "badge-positive"
    | Warning -> "badge-warning"

let badgeWidget (tone: BadgeTone) (text: string) : ReactElement =
    Html.span [ prop.classes [ "badge"; toneClass tone ]; prop.text text ]

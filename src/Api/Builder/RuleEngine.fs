namespace Api.Builder

open System
open Serilog
open Shared.Rules
open Shared.Zigbee.Domain

module RuleEngine =
    let log = Log.ForContext("Engine", "RuleEngine")

    let checkStateWithCon (cond: Scalar) (state: Scalar): bool =
        match state, cond with
        | TextValue s, TextValue c -> s.CompareTo c = 0
        | NumberValue s, NumberValue c -> s = c
        | BoolValue s, BoolValue c -> s = c
        | _, _ ->
            log.Warning(
                "Compare state and condition different types {s} = {c}",
                nameof(state),
                nameof(cond))
            false

    let checkStateAboveCon(cond: float)(state: Scalar): bool =
        match state with
        | NumberValue s -> cond < s
        | _ ->
            log.Warning( "Above only works with NumberValue types")
            false

    let checkProperty(property: string) (state: Map<string,Scalar>) : Scalar option =
        match Map.tryFind property state with
        | Some current -> Some current
        | None ->
            log.Debug("Could not find state {p}", property)
            None

    let rec evaluate (id: IeeeAddress) (state: DeviceState) (now: DateTimeOffset) (condition: Condition): bool =
        match condition with
        | PropertyEquals(device, property, value) ->
            state.Values
            |> checkProperty property
            |> Option.exists (checkStateWithCon value)
        | PropertyAbove(device, property, value) ->
            state.Values
            |> checkProperty property
            |> Option.exists (checkStateAboveCon value)
        | HeldFor(cond: Condition, time: TimeSpan) ->
            false
        | Not(cond: Condition) -> not (evaluate id state now cond)
        | All(cond: Condition list) -> cond |> List.forall(evaluate id state now)
        | Any(cond: Condition list) -> cond |> List.exists(evaluate id state now)
            

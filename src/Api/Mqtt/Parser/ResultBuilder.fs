namespace Api.Mqtt.Parser

type ResultBuilder() =
    member _.Return(value) = Ok value
    member _.ReturnFrom(result: Result<_, _>) = result
    member _.Bind(result, next) = Result.bind next result

[<AutoOpen>]
module ResultBuilder =
    let result = ResultBuilder()

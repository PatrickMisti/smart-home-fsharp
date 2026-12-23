namespace Api.ActorSystem.ShardRegion

open Akka.Actor
open Akka.FSharp

module RuleActor =

    let create(ruleId: string) (mediator: IActorRef) (system: Actor<obj>) =
        let rec loop() = actor {
            let! msg = system.Receive()
            return! loop()
        }

        loop()


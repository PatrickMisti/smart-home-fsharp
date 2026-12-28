namespace Shared

open Zigbee.Domain
open System

module Rules =
    
    type RuleId =
        private RuleId of Guid
            member _.create() = RuleId (Guid.NewGuid())
        
    type Condition =
    | PropertyEquals    of device: IeeeAddress * property: string * value: Scalar
    | PropertyAbove     of device: IeeeAddress * property: string * threshold: float
    | HeldFor           of Condition * duration: TimeSpan
    | All               of Condition list
    | Any               of Condition list
    | Not               of Condition

    type Action =
    | SetProperty       of device: IeeeAddress * property: string * value: Scalar
    | Notify            of message: string

    type Rule =
        {
            Id: RuleId
            Name: string
            Enabled: bool
            When: Condition
            Then: Action list
        }


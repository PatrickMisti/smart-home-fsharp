namespace Shared

/// A device in the smart home.
open Shared.Zigbee.Domain
/// Route scheme for Fable.Remoting, shared by server and client.
module Route =
    /// Builds routes such as /api/ISmartHomeApi/getDevices
    let builder (typeName: string) (methodName: string) = $"/api/%s{typeName}/%s{methodName}"

/// The remoting contract between Api and UI.
type ISmartHomeApi =
    {
        getCurrentDeviceAndState: unit -> Async<unit>
        /// Asks the device to report its state. The new state arrives through the device stream.
        refreshDeviceState: IeeeAddress -> Async<Result<unit, string>>
    }


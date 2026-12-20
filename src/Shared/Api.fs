namespace Shared

/// A device in the smart home.
type Device =
    { Id: string
      Name: string
      IsOnline: bool }

/// Route scheme for Fable.Remoting, shared by server and client.
module Route =
    /// Builds routes such as /api/ISmartHomeApi/getDevices
    let builder (typeName: string) (methodName: string) = $"/api/%s{typeName}/%s{methodName}"

/// The remoting contract between Api and UI.
type ISmartHomeApi =
    { getDevices: unit -> Async<Device list> }

module Api.Tests.ActorSystem.MqttTopicTests

open Xunit
open Api.ActorSystem.Infrastructur

[<Theory>]
[<InlineData("zigbee2mqtt/living_lamp", "living_lamp")>]
[<InlineData("zigbee2mqtt/living_lamp/availability", "living_lamp")>]
[<InlineData("zigbee2mqtt/kitchen/ceiling", "kitchen/ceiling")>]
[<InlineData("zigbee2mqtt/hall/availability_sensor", "hall/availability_sensor")>]
[<InlineData("zigbee2mqtt/kitchen/ceiling/availability", "kitchen/ceiling")>]
let ``Device topic yields only the friendly name`` (topic: string, expected: string) =
    Assert.Equal(expected, MqttTopic.parseTopic topic)

[<Theory>]
[<InlineData("zigbee2mqtt/living_lamp/set")>]
[<InlineData("zigbee2mqtt/living_lamp/get")>]
[<InlineData("zigbee2mqtt/kitchen/ceiling/set")>]
let ``Command topics yield no friendly name`` (topic: string) =
    Assert.Equal("", MqttTopic.parseTopic topic)

[<Theory>]
[<InlineData("zigbee2mqtt/bridge/devices")>]
[<InlineData("zigbee2mqtt/bridge/state")>]
[<InlineData("other/living_lamp")>]
[<InlineData("")>]
let ``Bridge and foreign topics yield no friendly name`` (topic: string) =
    Assert.Equal("", MqttTopic.parseTopic topic)

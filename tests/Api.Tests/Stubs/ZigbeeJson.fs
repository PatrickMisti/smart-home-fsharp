module Shared.Tests.Stubs.ZigbeeJson

let zigbeeDevicesJson = """
[
  {
    "disabled": false,
    "endpoints": {
      "1": {
        "bindings": [],
        "clusters": {
          "input": [],
          "output": []
        },
        "configured_reportings": [],
        "scenes": []
      },
      "10": {
        "bindings": [],
        "clusters": {
          "input": [],
          "output": []
        },
        "configured_reportings": [],
        "scenes": []
      },
      "11": {
        "bindings": [],
        "clusters": {
          "input": [
            "ssIasAce",
            "genTime"
          ],
          "output": [
            "ssIasZone",
            "ssIasWd"
          ]
        },
        "configured_reportings": [],
        "scenes": []
      },
      "110": {
        "bindings": [],
        "clusters": {
          "input": [],
          "output": []
        },
        "configured_reportings": [],
        "scenes": []
      },
      "12": {
        "bindings": [],
        "clusters": {
          "input": [],
          "output": []
        },
        "configured_reportings": [],
        "scenes": []
      },
      "13": {
        "bindings": [],
        "clusters": {
          "input": [
            "genOta"
          ],
          "output": []
        },
        "configured_reportings": [],
        "scenes": []
      },
      "2": {
        "bindings": [],
        "clusters": {
          "input": [],
          "output": []
        },
        "configured_reportings": [],
        "scenes": []
      },
      "239": {
        "bindings": [],
        "clusters": {
          "input": [],
          "output": []
        },
        "configured_reportings": [],
        "scenes": []
      },
      "242": {
        "bindings": [],
        "clusters": {
          "input": [],
          "output": []
        },
        "configured_reportings": [],
        "scenes": []
      },
      "3": {
        "bindings": [],
        "clusters": {
          "input": [],
          "output": []
        },
        "configured_reportings": [],
        "scenes": []
      },
      "4": {
        "bindings": [],
        "clusters": {
          "input": [],
          "output": []
        },
        "configured_reportings": [],
        "scenes": []
      },
      "47": {
        "bindings": [],
        "clusters": {
          "input": [],
          "output": []
        },
        "configured_reportings": [],
        "scenes": []
      },
      "5": {
        "bindings": [],
        "clusters": {
          "input": [],
          "output": []
        },
        "configured_reportings": [],
        "scenes": []
      },
      "6": {
        "bindings": [],
        "clusters": {
          "input": [],
          "output": []
        },
        "configured_reportings": [],
        "scenes": []
      },
      "8": {
        "bindings": [],
        "clusters": {
          "input": [],
          "output": []
        },
        "configured_reportings": [],
        "scenes": []
      }
    },
    "friendly_name": "Coordinator",
    "ieee_address": "0x00124b0031df1e9f",
    "interview_completed": true,
    "interview_state": "SUCCESSFUL",
    "interviewing": false,
    "network_address": 0,
    "supported": true,
    "type": "Coordinator"
  },
  {
    "date_code": "20250711",
    "definition": {
      "description": "Temperature and humidity sensor",
      "exposes": [
        {
          "access": 5,
          "category": "diagnostic",
          "description": "Remaining battery in %",
          "label": "Battery",
          "name": "battery",
          "property": "battery",
          "type": "numeric",
          "unit": "%",
          "value_max": 100,
          "value_min": 0
        },
        {
          "access": 5,
          "description": "Measured temperature value",
          "label": "Temperature",
          "name": "temperature",
          "property": "temperature",
          "type": "numeric",
          "unit": "°C"
        },
        {
          "access": 5,
          "description": "Measured relative humidity",
          "label": "Humidity",
          "name": "humidity",
          "property": "humidity",
          "type": "numeric",
          "unit": "%"
        },
        {
          "access": 7,
          "category": "config",
          "description": "Offset to add/subtract to the reported temperature",
          "label": "Temperature calibration",
          "name": "temperature_calibration",
          "property": "temperature_calibration",
          "type": "numeric",
          "unit": "°C",
          "value_max": 50,
          "value_min": -50,
          "value_step": 0.1
        },
        {
          "access": 7,
          "category": "config",
          "description": "Offset to add/subtract to the reported relative humidity",
          "label": "Humidity calibration",
          "name": "humidity_calibration",
          "property": "humidity_calibration",
          "type": "numeric",
          "unit": "%",
          "value_max": 50,
          "value_min": -50,
          "value_step": 0.1
        },
        {
          "access": 1,
          "category": "diagnostic",
          "description": "Link quality (signal strength)",
          "label": "Linkquality",
          "name": "linkquality",
          "property": "linkquality",
          "type": "numeric",
          "unit": "lqi",
          "value_max": 255,
          "value_min": 0
        }
      ],
      "model": "SNZB-02P",
      "options": [
        {
          "access": 2,
          "description": "Calibrates the temperature value (absolute offset), takes into effect on next report of device.",
          "label": "Temperature calibration",
          "name": "temperature_calibration",
          "property": "temperature_calibration",
          "type": "numeric",
          "value_step": 0.1
        },
        {
          "access": 2,
          "description": "Number of digits after decimal point for temperature, takes into effect on next report of device. This option can only decrease the precision, not increase it.",
          "label": "Temperature precision",
          "name": "temperature_precision",
          "property": "temperature_precision",
          "type": "numeric",
          "value_max": 3,
          "value_min": 0
        },
        {
          "access": 2,
          "description": "Calibrates the humidity value (absolute offset), takes into effect on next report of device.",
          "label": "Humidity calibration",
          "name": "humidity_calibration",
          "property": "humidity_calibration",
          "type": "numeric",
          "value_step": 0.1
        },
        {
          "access": 2,
          "description": "Number of digits after decimal point for humidity, takes into effect on next report of device. This option can only decrease the precision, not increase it.",
          "label": "Humidity precision",
          "name": "humidity_precision",
          "property": "humidity_precision",
          "type": "numeric",
          "value_max": 3,
          "value_min": 0
        }
      ],
      "source": "native",
      "supports_ota": true,
      "vendor": "SONOFF",
      "version": "0.0.0"
    },
    "disabled": false,
    "endpoints": {
      "1": {
        "bindings": [
          {
            "cluster": "genPollCtrl",
            "target": {
              "endpoint": 1,
              "ieee_address": "0x00124b0031df1e9f",
              "type": "endpoint"
            }
          },
          {
            "cluster": "genPowerCfg",
            "target": {
              "endpoint": 1,
              "ieee_address": "0x00124b0031df1e9f",
              "type": "endpoint"
            }
          },
          {
            "cluster": "msTemperatureMeasurement",
            "target": {
              "endpoint": 1,
              "ieee_address": "0x00124b0031df1e9f",
              "type": "endpoint"
            }
          },
          {
            "cluster": "msRelativeHumidity",
            "target": {
              "endpoint": 1,
              "ieee_address": "0x00124b0031df1e9f",
              "type": "endpoint"
            }
          }
        ],
        "clusters": {
          "input": [
            "genBasic",
            "genPowerCfg",
            "genIdentify",
            "genPollCtrl",
            "msTemperatureMeasurement",
            "msRelativeHumidity",
            "manuSpecificAmazonWWAH",
            "customSonoffSnzb02p"
          ],
          "output": [
            "genOta"
          ]
        },
        "configured_reportings": [
          {
            "attribute": "batteryPercentageRemaining",
            "cluster": "genPowerCfg",
            "maximum_report_interval": 65000,
            "minimum_report_interval": 3600,
            "reportable_change": 10
          },
          {
            "attribute": "measuredValue",
            "cluster": "msTemperatureMeasurement",
            "maximum_report_interval": 3600,
            "minimum_report_interval": 10,
            "reportable_change": 100
          },
          {
            "attribute": "measuredValue",
            "cluster": "msRelativeHumidity",
            "maximum_report_interval": 3600,
            "minimum_report_interval": 10,
            "reportable_change": 100
          }
        ],
        "scenes": []
      }
    },
    "friendly_name": "environment/temp",
    "ieee_address": "0xb0e8e8fffe096f19",
    "interview_completed": true,
    "interview_state": "SUCCESSFUL",
    "interviewing": false,
    "manufacturer": "eWeLink",
    "model_id": "SNZB-02P",
    "network_address": 12049,
    "power_source": "Battery",
    "software_build_id": "2.2.0",
    "supported": true,
    "type": "EndDevice"
  },
  {
    "date_code": "20230908",
    "definition": {
      "description": "Wireless button",
      "exposes": [
        {
          "access": 5,
          "category": "diagnostic",
          "description": "Remaining battery in %",
          "label": "Battery",
          "name": "battery",
          "property": "battery",
          "type": "numeric",
          "unit": "%",
          "value_max": 100,
          "value_min": 0
        },
        {
          "access": 5,
          "category": "diagnostic",
          "description": "Reported battery voltage in millivolts",
          "label": "Voltage",
          "name": "voltage",
          "property": "voltage",
          "type": "numeric",
          "unit": "mV"
        },
        {
          "access": 1,
          "category": "diagnostic",
          "description": "Triggered action (e.g. a button click)",
          "label": "Action",
          "name": "action",
          "property": "action",
          "type": "enum",
          "values": [
            "single",
            "double",
            "long"
          ]
        },
        {
          "access": 1,
          "category": "diagnostic",
          "description": "Link quality (signal strength)",
          "label": "Linkquality",
          "name": "linkquality",
          "property": "linkquality",
          "type": "numeric",
          "unit": "lqi",
          "value_max": 255,
          "value_min": 0
        }
      ],
      "model": "SNZB-01P",
      "options": [],
      "source": "native",
      "supports_ota": true,
      "vendor": "SONOFF",
      "version": "0.0.0"
    },
    "disabled": false,
    "endpoints": {
      "1": {
        "bindings": [
          {
            "cluster": "genPollCtrl",
            "target": {
              "endpoint": 1,
              "ieee_address": "0x00124b0031df1e9f",
              "type": "endpoint"
            }
          },
          {
            "cluster": "genOnOff",
            "target": {
              "endpoint": 1,
              "ieee_address": "0x00124b0031df1e9f",
              "type": "endpoint"
            }
          },
          {
            "cluster": "genPowerCfg",
            "target": {
              "endpoint": 1,
              "ieee_address": "0x00124b0031df1e9f",
              "type": "endpoint"
            }
          }
        ],
        "clusters": {
          "input": [
            "genBasic",
            "genPowerCfg",
            "genIdentify",
            "genPollCtrl",
            "manuSpecificAmazonWWAH"
          ],
          "output": [
            "genIdentify",
            "genOnOff",
            "genOta"
          ]
        },
        "configured_reportings": [
          {
            "attribute": "batteryPercentageRemaining",
            "cluster": "genPowerCfg",
            "maximum_report_interval": 7200,
            "minimum_report_interval": 3600,
            "reportable_change": 0
          },
          {
            "attribute": "batteryVoltage",
            "cluster": "genPowerCfg",
            "maximum_report_interval": 7200,
            "minimum_report_interval": 3600,
            "reportable_change": 0
          }
        ],
        "scenes": []
      }
    },
    "friendly_name": "button/living_room",
    "ieee_address": "0xb48931fffe3b361f",
    "interview_completed": true,
    "interview_state": "SUCCESSFUL",
    "interviewing": false,
    "manufacturer": "eWeLink",
    "model_id": "SNZB-01P",
    "network_address": 34966,
    "power_source": "Battery",
    "software_build_id": "2.2.0",
    "supported": true,
    "type": "EndDevice"
  },
  {
    "date_code": "",
    "definition": {
      "description": "Smart light switch - 1 gang",
      "exposes": [
        {
          "features": [
            {
              "access": 7,
              "description": "On/off state of the switch",
              "label": "State",
              "name": "state",
              "property": "state",
              "type": "binary",
              "value_off": "OFF",
              "value_on": "ON",
              "value_toggle": "TOGGLE"
            }
          ],
          "type": "switch"
        },
        {
          "access": 7,
          "category": "config",
          "description": "Controls the behavior when the device is powered on after power loss",
          "label": "Power-on behavior",
          "name": "power_on_behavior",
          "property": "power_on_behavior",
          "type": "enum",
          "values": [
            "off",
            "previous",
            "on"
          ]
        },
        {
          "access": 7,
          "category": "config",
          "description": "Mode of the backlight",
          "label": "Backlight mode",
          "name": "backlight_mode",
          "property": "backlight_mode",
          "type": "enum",
          "values": [
            "off",
            "normal",
            "inverted"
          ]
        },
        {
          "access": 1,
          "category": "diagnostic",
          "description": "Link quality (signal strength)",
          "label": "Linkquality",
          "name": "linkquality",
          "property": "linkquality",
          "type": "numeric",
          "unit": "lqi",
          "value_max": 255,
          "value_min": 0
        }
      ],
      "model": "TS0011",
      "options": [
        {
          "access": 2,
          "description": "Reply to Tuya-specific time synchronization requests: \"1970\" - Reply with seconds since 1970/01/01 (recommended, should stop the device from asking), \"2000\" - Reply with seconds since 2000/01/01 (use if the weekday is wrong with 1970), \"off\" - Don't reply (use if replying causes too much traffic). Default for this device: \"off\"",
          "label": "Time start",
          "name": "time_start",
          "property": "time_start",
          "type": "enum",
          "values": [
            "1970",
            "2000",
            "off"
          ]
        },
        {
          "access": 2,
          "description": "State actions will also be published as 'action' when true (default false).",
          "label": "State action",
          "name": "state_action",
          "property": "state_action",
          "type": "binary",
          "value_off": false,
          "value_on": true
        }
      ],
      "source": "native",
      "supports_ota": false,
      "vendor": "Tuya",
      "version": "0.0.0"
    },
    "disabled": false,
    "endpoints": {
      "1": {
        "bindings": [
          {
            "cluster": "genOnOff",
            "target": {
              "endpoint": 1,
              "ieee_address": "0x00124b0031df1e9f",
              "type": "endpoint"
            }
          }
        ],
        "clusters": {
          "input": [
            "genIdentify",
            "genGroups",
            "genScenes",
            "genOnOff",
            "genBasic"
          ],
          "output": [
            "genOta",
            "genTime"
          ]
        },
        "configured_reportings": [],
        "scenes": []
      }
    },
    "friendly_name": "switch/living_room",
    "ieee_address": "0xa4c138f0fe368eff",
    "interview_completed": true,
    "interview_state": "SUCCESSFUL",
    "interviewing": false,
    "manufacturer": "_TZ3000_aetquff4",
    "model_id": "TS0011",
    "network_address": 5785,
    "power_source": "Battery",
    "supported": true,
    "type": "EndDevice"
  },
  {
    "definition": {
      "description": "Power strip 4 Gen4",
      "exposes": [
        {
          "endpoint": "1",
          "features": [
            {
              "access": 7,
              "description": "On/off state of the switch",
              "endpoint": "1",
              "label": "State",
              "name": "state",
              "property": "state_1",
              "type": "binary",
              "value_off": "OFF",
              "value_on": "ON",
              "value_toggle": "TOGGLE"
            }
          ],
          "type": "switch"
        },
        {
          "endpoint": "2",
          "features": [
            {
              "access": 7,
              "description": "On/off state of the switch",
              "endpoint": "2",
              "label": "State",
              "name": "state",
              "property": "state_2",
              "type": "binary",
              "value_off": "OFF",
              "value_on": "ON",
              "value_toggle": "TOGGLE"
            }
          ],
          "type": "switch"
        },
        {
          "endpoint": "3",
          "features": [
            {
              "access": 7,
              "description": "On/off state of the switch",
              "endpoint": "3",
              "label": "State",
              "name": "state",
              "property": "state_3",
              "type": "binary",
              "value_off": "OFF",
              "value_on": "ON",
              "value_toggle": "TOGGLE"
            }
          ],
          "type": "switch"
        },
        {
          "endpoint": "4",
          "features": [
            {
              "access": 7,
              "description": "On/off state of the switch",
              "endpoint": "4",
              "label": "State",
              "name": "state",
              "property": "state_4",
              "type": "binary",
              "value_off": "OFF",
              "value_on": "ON",
              "value_toggle": "TOGGLE"
            }
          ],
          "type": "switch"
        },
        {
          "access": 5,
          "description": "Instantaneous measured power",
          "endpoint": "1",
          "label": "Power",
          "name": "power",
          "property": "power_1",
          "type": "numeric",
          "unit": "W"
        },
        {
          "access": 5,
          "description": "Instantaneous measured power",
          "endpoint": "2",
          "label": "Power",
          "name": "power",
          "property": "power_2",
          "type": "numeric",
          "unit": "W"
        },
        {
          "access": 5,
          "description": "Instantaneous measured power",
          "endpoint": "3",
          "label": "Power",
          "name": "power",
          "property": "power_3",
          "type": "numeric",
          "unit": "W"
        },
        {
          "access": 5,
          "description": "Instantaneous measured power",
          "endpoint": "4",
          "label": "Power",
          "name": "power",
          "property": "power_4",
          "type": "numeric",
          "unit": "W"
        },
        {
          "access": 5,
          "description": "Measured electrical potential value",
          "endpoint": "1",
          "homeassistant": {
            "entityCategory": "diagnostic"
          },
          "label": "Voltage",
          "name": "voltage",
          "property": "voltage_1",
          "type": "numeric",
          "unit": "V"
        },
        {
          "access": 5,
          "description": "Measured electrical potential value",
          "endpoint": "2",
          "homeassistant": {
            "entityCategory": "diagnostic"
          },
          "label": "Voltage",
          "name": "voltage",
          "property": "voltage_2",
          "type": "numeric",
          "unit": "V"
        },
        {
          "access": 5,
          "description": "Measured electrical potential value",
          "endpoint": "3",
          "homeassistant": {
            "entityCategory": "diagnostic"
          },
          "label": "Voltage",
          "name": "voltage",
          "property": "voltage_3",
          "type": "numeric",
          "unit": "V"
        },
        {
          "access": 5,
          "description": "Measured electrical potential value",
          "endpoint": "4",
          "homeassistant": {
            "entityCategory": "diagnostic"
          },
          "label": "Voltage",
          "name": "voltage",
          "property": "voltage_4",
          "type": "numeric",
          "unit": "V"
        },
        {
          "access": 5,
          "description": "Measured electrical AC frequency",
          "endpoint": "1",
          "homeassistant": {
            "entityCategory": "diagnostic"
          },
          "label": "AC frequency",
          "name": "ac_frequency",
          "property": "ac_frequency_1",
          "type": "numeric",
          "unit": "Hz"
        },
        {
          "access": 5,
          "description": "Measured electrical AC frequency",
          "endpoint": "2",
          "homeassistant": {
            "entityCategory": "diagnostic"
          },
          "label": "AC frequency",
          "name": "ac_frequency",
          "property": "ac_frequency_2",
          "type": "numeric",
          "unit": "Hz"
        },
        {
          "access": 5,
          "description": "Measured electrical AC frequency",
          "endpoint": "3",
          "homeassistant": {
            "entityCategory": "diagnostic"
          },
          "label": "AC frequency",
          "name": "ac_frequency",
          "property": "ac_frequency_3",
          "type": "numeric",
          "unit": "Hz"
        },
        {
          "access": 5,
          "description": "Measured electrical AC frequency",
          "endpoint": "4",
          "homeassistant": {
            "entityCategory": "diagnostic"
          },
          "label": "AC frequency",
          "name": "ac_frequency",
          "property": "ac_frequency_4",
          "type": "numeric",
          "unit": "Hz"
        },
        {
          "access": 5,
          "description": "Instantaneous measured electrical current",
          "endpoint": "1",
          "label": "Current",
          "name": "current",
          "property": "current_1",
          "type": "numeric",
          "unit": "A"
        },
        {
          "access": 5,
          "description": "Instantaneous measured electrical current",
          "endpoint": "2",
          "label": "Current",
          "name": "current",
          "property": "current_2",
          "type": "numeric",
          "unit": "A"
        },
        {
          "access": 5,
          "description": "Instantaneous measured electrical current",
          "endpoint": "3",
          "label": "Current",
          "name": "current",
          "property": "current_3",
          "type": "numeric",
          "unit": "A"
        },
        {
          "access": 5,
          "description": "Instantaneous measured electrical current",
          "endpoint": "4",
          "label": "Current",
          "name": "current",
          "property": "current_4",
          "type": "numeric",
          "unit": "A"
        },
        {
          "access": 5,
          "description": "Sum of consumed energy",
          "endpoint": "1",
          "label": "Energy",
          "name": "energy",
          "property": "energy_1",
          "type": "numeric",
          "unit": "kWh"
        },
        {
          "access": 5,
          "description": "Sum of consumed energy",
          "endpoint": "2",
          "label": "Energy",
          "name": "energy",
          "property": "energy_2",
          "type": "numeric",
          "unit": "kWh"
        },
        {
          "access": 5,
          "description": "Sum of consumed energy",
          "endpoint": "3",
          "label": "Energy",
          "name": "energy",
          "property": "energy_3",
          "type": "numeric",
          "unit": "kWh"
        },
        {
          "access": 5,
          "description": "Sum of consumed energy",
          "endpoint": "4",
          "label": "Energy",
          "name": "energy",
          "property": "energy_4",
          "type": "numeric",
          "unit": "kWh"
        },
        {
          "access": 3,
          "category": "config",
          "description": "Controls the behaviour of the LED rings around the sockets. The device cannot report this back over Zigbee, so it shows what was last set from here",
          "label": "LED Mode",
          "name": "led_mode",
          "property": "led_mode",
          "type": "enum",
          "values": [
            "off",
            "switch",
            "power"
          ]
        },
        {
          "access": 3,
          "category": "config",
          "description": "Colors of the LED rings while the LED mode is 'switch'. The device cannot report this back over Zigbee, so it shows what was last set from here",
          "features": [
            {
              "access": 3,
              "label": "Red (on)",
              "name": "on_r",
              "property": "on_r",
              "type": "numeric",
              "unit": "%",
              "value_max": 100,
              "value_min": 0,
              "value_step": 1
            },
            {
              "access": 3,
              "label": "Green (on)",
              "name": "on_g",
              "property": "on_g",
              "type": "numeric",
              "unit": "%",
              "value_max": 100,
              "value_min": 0,
              "value_step": 1
            },
            {
              "access": 3,
              "label": "Blue (on)",
              "name": "on_b",
              "property": "on_b",
              "type": "numeric",
              "unit": "%",
              "value_max": 100,
              "value_min": 0,
              "value_step": 1
            },
            {
              "access": 3,
              "label": "Brightness (on)",
              "name": "on_brightness",
              "property": "on_brightness",
              "type": "numeric",
              "unit": "%",
              "value_max": 100,
              "value_min": 0,
              "value_step": 1
            },
            {
              "access": 3,
              "label": "Red (off)",
              "name": "off_r",
              "property": "off_r",
              "type": "numeric",
              "unit": "%",
              "value_max": 100,
              "value_min": 0,
              "value_step": 1
            },
            {
              "access": 3,
              "label": "Green (off)",
              "name": "off_g",
              "property": "off_g",
              "type": "numeric",
              "unit": "%",
              "value_max": 100,
              "value_min": 0,
              "value_step": 1
            },
            {
              "access": 3,
              "label": "Blue (off)",
              "name": "off_b",
              "property": "off_b",
              "type": "numeric",
              "unit": "%",
              "value_max": 100,
              "value_min": 0,
              "value_step": 1
            },
            {
              "access": 3,
              "label": "Brightness (off)",
              "name": "off_brightness",
              "property": "off_brightness",
              "type": "numeric",
              "unit": "%",
              "value_max": 100,
              "value_min": 0,
              "value_step": 1
            }
          ],
          "label": "LED colors in 'switch' mode",
          "name": "led_colors",
          "property": "led_colors",
          "type": "composite"
        },
        {
          "access": 3,
          "category": "config",
          "description": "Brightness of the LED rings while the LED mode is 'power'. The device cannot report this back over Zigbee, so it shows what was last set from here",
          "label": "LED brightness in 'power' mode",
          "name": "led_power_brightness",
          "property": "led_power_brightness",
          "type": "numeric",
          "unit": "%",
          "value_max": 100,
          "value_min": 0,
          "value_step": 1
        },
        {
          "access": 3,
          "category": "config",
          "description": "Adjust LED brightness during night time. The device cannot report this back over Zigbee, so it shows what was last set from here",
          "features": [
            {
              "access": 3,
              "label": "Enable",
              "name": "enable",
              "property": "enable",
              "type": "binary",
              "value_off": false,
              "value_on": true
            },
            {
              "access": 3,
              "label": "Brightness",
              "name": "brightness",
              "property": "brightness",
              "type": "numeric",
              "unit": "%",
              "value_max": 100,
              "value_min": 0,
              "value_step": 1
            },
            {
              "access": 3,
              "description": "hh:mm",
              "label": "Active from",
              "name": "from",
              "property": "from",
              "type": "text"
            },
            {
              "access": 3,
              "description": "hh:mm",
              "label": "Active until",
              "name": "until",
              "property": "until",
              "type": "text"
            }
          ],
          "label": "LED night mode",
          "name": "led_night_mode",
          "property": "led_night_mode",
          "type": "composite"
        },
        {
          "access": 3,
          "category": "config",
          "description": "Whether each socket button switches its own socket or is detached. The device cannot report this back over Zigbee, so it shows what was last set from here",
          "features": [
            {
              "access": 3,
              "label": "Endpoint: 1",
              "name": "switch_0",
              "property": "switch_0",
              "type": "binary",
              "value_off": "detached",
              "value_on": "momentary"
            },
            {
              "access": 3,
              "label": "Endpoint: 2",
              "name": "switch_1",
              "property": "switch_1",
              "type": "binary",
              "value_off": "detached",
              "value_on": "momentary"
            },
            {
              "access": 3,
              "label": "Endpoint: 3",
              "name": "switch_2",
              "property": "switch_2",
              "type": "binary",
              "value_off": "detached",
              "value_on": "momentary"
            },
            {
              "access": 3,
              "label": "Endpoint: 4",
              "name": "switch_3",
              "property": "switch_3",
              "type": "binary",
              "value_off": "detached",
              "value_on": "momentary"
            }
          ],
          "label": "Buttons enabled",
          "name": "buttons_enabled",
          "property": "buttons_enabled",
          "type": "composite"
        },
        {
          "access": 3,
          "category": "config",
          "description": "Behavior of the socket after a power outage. 'previous' restores the last known state.",
          "endpoint": "1",
          "label": "Power on behavior",
          "name": "power_on_behavior",
          "property": "power_on_behavior_1",
          "type": "enum",
          "values": [
            "off",
            "on",
            "previous",
            "match_input"
          ]
        },
        {
          "access": 3,
          "category": "config",
          "description": "Behavior of the socket after a power outage. 'previous' restores the last known state.",
          "endpoint": "2",
          "label": "Power on behavior",
          "name": "power_on_behavior",
          "property": "power_on_behavior_2",
          "type": "enum",
          "values": [
            "off",
            "on",
            "previous",
            "match_input"
          ]
        },
        {
          "access": 3,
          "category": "config",
          "description": "Behavior of the socket after a power outage. 'previous' restores the last known state.",
          "endpoint": "3",
          "label": "Power on behavior",
          "name": "power_on_behavior",
          "property": "power_on_behavior_3",
          "type": "enum",
          "values": [
            "off",
            "on",
            "previous",
            "match_input"
          ]
        },
        {
          "access": 3,
          "category": "config",
          "description": "Behavior of the socket after a power outage. 'previous' restores the last known state.",
          "endpoint": "4",
          "label": "Power on behavior",
          "name": "power_on_behavior",
          "property": "power_on_behavior_4",
          "type": "enum",
          "values": [
            "off",
            "on",
            "previous",
            "match_input"
          ]
        },
        {
          "access": 5,
          "category": "diagnostic",
          "description": "Current connection status",
          "label": "Wi-Fi status",
          "name": "wifi_status",
          "property": "wifi_status",
          "type": "text"
        },
        {
          "access": 5,
          "category": "diagnostic",
          "description": "IP address currently assigned to the device",
          "label": "IP address",
          "name": "ip_address",
          "property": "ip_address",
          "type": "text"
        },
        {
          "access": 5,
          "category": "diagnostic",
          "description": "Indicates whether DHCP is used to automatically assign network settings",
          "label": "DHCP enabled",
          "name": "dhcp_enabled",
          "property": "dhcp_enabled",
          "type": "binary",
          "value_off": false,
          "value_on": true
        },
        {
          "access": 7,
          "category": "config",
          "features": [
            {
              "access": 3,
              "description": "Enable/disable Wi-Fi connectivity",
              "label": "Wi-Fi enabled",
              "name": "enabled",
              "property": "enabled",
              "type": "binary",
              "value_off": false,
              "value_on": true
            },
            {
              "access": 3,
              "description": "Name (SSID) of the Wi-Fi network to connect to",
              "label": "Network",
              "name": "ssid",
              "property": "ssid",
              "type": "text"
            },
            {
              "access": 2,
              "description": "Password for the selected Wi-Fi network",
              "label": "Password",
              "name": "password",
              "property": "password",
              "type": "text"
            },
            {
              "access": 3,
              "description": "Manually assigned IP address (used when DHCP is disabled)",
              "label": "IPv4 address",
              "name": "static_ip",
              "property": "static_ip",
              "type": "text"
            },
            {
              "access": 3,
              "description": "Subnet mask for the static IP configuration",
              "label": "Network mask",
              "name": "net_mask",
              "property": "net_mask",
              "type": "text"
            },
            {
              "access": 3,
              "description": "Default gateway address for static IP configuration",
              "label": "Gateway",
              "name": "gateway",
              "property": "gateway",
              "type": "text"
            },
            {
              "access": 3,
              "description": "Name server address for static IP configuration",
              "label": "DNS",
              "name": "name_server",
              "property": "name_server",
              "type": "text"
            }
          ],
          "label": "Wi-Fi Configuration",
          "name": "wifi_config",
          "property": "wifi_config",
          "type": "composite"
        },
        {
          "access": 2,
          "category": "config",
          "description": "Initiate device identification",
          "label": "Identify",
          "name": "identify",
          "property": "identify",
          "type": "enum",
          "values": [
            "identify"
          ]
        },
        {
          "access": 1,
          "category": "diagnostic",
          "description": "Link quality (signal strength)",
          "label": "Linkquality",
          "name": "linkquality",
          "property": "linkquality",
          "type": "numeric",
          "unit": "lqi",
          "value_max": 255,
          "value_min": 0
        }
      ],
      "model": "S4PL-00416EU",
      "options": [
        {
          "access": 2,
          "description": "Full Wi-Fi SSID to use when the Shelly Wi-Fi setup cluster reports a shortened network name",
          "label": "Shelly wifi ssid",
          "name": "shelly_wifi_ssid",
          "property": "shelly_wifi_ssid",
          "type": "text"
        },
        {
          "access": 2,
          "description": "Calibrates the power value (percentual offset), takes into effect on next report of device.",
          "label": "Power calibration",
          "name": "power_calibration",
          "property": "power_calibration",
          "type": "numeric",
          "value_step": 0.1
        },
        {
          "access": 2,
          "description": "Number of digits after decimal point for power, takes into effect on next report of device. This option can only decrease the precision, not increase it.",
          "label": "Power precision",
          "name": "power_precision",
          "property": "power_precision",
          "type": "numeric",
          "value_max": 3,
          "value_min": 0
        },
        {
          "access": 2,
          "description": "Calibrates the voltage value (percentual offset), takes into effect on next report of device.",
          "label": "Voltage calibration",
          "name": "voltage_calibration",
          "property": "voltage_calibration",
          "type": "numeric",
          "value_step": 0.1
        },
        {
          "access": 2,
          "description": "Number of digits after decimal point for voltage, takes into effect on next report of device. This option can only decrease the precision, not increase it.",
          "label": "Voltage precision",
          "name": "voltage_precision",
          "property": "voltage_precision",
          "type": "numeric",
          "value_max": 3,
          "value_min": 0
        },
        {
          "access": 2,
          "description": "Calibrates the ac_frequency value (absolute offset), takes into effect on next report of device.",
          "label": "Ac frequency calibration",
          "name": "ac_frequency_calibration",
          "property": "ac_frequency_calibration",
          "type": "numeric",
          "value_step": 0.1
        },
        {
          "access": 2,
          "description": "Number of digits after decimal point for ac_frequency, takes into effect on next report of device. This option can only decrease the precision, not increase it.",
          "label": "Ac frequency precision",
          "name": "ac_frequency_precision",
          "property": "ac_frequency_precision",
          "type": "numeric",
          "value_max": 3,
          "value_min": 0
        },
        {
          "access": 2,
          "description": "Calibrates the current value (percentual offset), takes into effect on next report of device.",
          "label": "Current calibration",
          "name": "current_calibration",
          "property": "current_calibration",
          "type": "numeric",
          "value_step": 0.1
        },
        {
          "access": 2,
          "description": "Number of digits after decimal point for current, takes into effect on next report of device. This option can only decrease the precision, not increase it.",
          "label": "Current precision",
          "name": "current_precision",
          "property": "current_precision",
          "type": "numeric",
          "value_max": 3,
          "value_min": 0
        },
        {
          "access": 2,
          "description": "Calibrates the energy value (percentual offset), takes into effect on next report of device.",
          "label": "Energy calibration",
          "name": "energy_calibration",
          "property": "energy_calibration",
          "type": "numeric",
          "value_step": 0.1
        },
        {
          "access": 2,
          "description": "Number of digits after decimal point for energy, takes into effect on next report of device. This option can only decrease the precision, not increase it.",
          "label": "Energy precision",
          "name": "energy_precision",
          "property": "energy_precision",
          "type": "numeric",
          "value_max": 3,
          "value_min": 0
        },
        {
          "access": 2,
          "description": "Sets the duration of the identification procedure in seconds (i.e., how long the device would flash).The value ranges from 1 to 30 seconds (default: 3).",
          "label": "Identify timeout",
          "name": "identify_timeout",
          "property": "identify_timeout",
          "type": "numeric",
          "value_max": 30,
          "value_min": 1
        },
        {
          "access": 2,
          "description": "State actions will also be published as 'action' when true (default false).",
          "label": "State action",
          "name": "state_action",
          "property": "state_action",
          "type": "binary",
          "value_off": false,
          "value_on": true
        }
      ],
      "source": "native",
      "supports_ota": false,
      "vendor": "Shelly",
      "version": "0.0.1"
    },
    "disabled": false,
    "endpoints": {
      "1": {
        "bindings": [
          {
            "cluster": "genOnOff",
            "target": {
              "endpoint": 1,
              "ieee_address": "0x00124b0031df1e9f",
              "type": "endpoint"
            }
          },
          {
            "cluster": "haElectricalMeasurement",
            "target": {
              "endpoint": 1,
              "ieee_address": "0x00124b0031df1e9f",
              "type": "endpoint"
            }
          },
          {
            "cluster": "seMetering",
            "target": {
              "endpoint": 1,
              "ieee_address": "0x00124b0031df1e9f",
              "type": "endpoint"
            }
          }
        ],
        "clusters": {
          "input": [
            "genBasic",
            "genIdentify",
            "genGroups",
            "genScenes",
            "genOnOff",
            "haElectricalMeasurement",
            "seMetering"
          ],
          "output": []
        },
        "configured_reportings": [
          {
            "attribute": "onOff",
            "cluster": "genOnOff",
            "maximum_report_interval": 65000,
            "minimum_report_interval": 0,
            "reportable_change": 1
          },
          {
            "attribute": "activePower",
            "cluster": "haElectricalMeasurement",
            "maximum_report_interval": 65000,
            "minimum_report_interval": 10,
            "reportable_change": 6
          },
          {
            "attribute": "rmsCurrent",
            "cluster": "haElectricalMeasurement",
            "maximum_report_interval": 65000,
            "minimum_report_interval": 10,
            "reportable_change": 60
          },
          {
            "attribute": "acFrequency",
            "cluster": "haElectricalMeasurement",
            "maximum_report_interval": 65000,
            "minimum_report_interval": 10,
            "reportable_change": 125
          },
          {
            "attribute": "rmsVoltage",
            "cluster": "haElectricalMeasurement",
            "maximum_report_interval": 65000,
            "minimum_report_interval": 10,
            "reportable_change": 625
          },
          {
            "attribute": "currentSummDelivered",
            "cluster": "seMetering",
            "maximum_report_interval": 65000,
            "minimum_report_interval": 10,
            "reportable_change": 125000
          }
        ],
        "name": "1",
        "scenes": []
      },
      "2": {
        "bindings": [
          {
            "cluster": "genOnOff",
            "target": {
              "endpoint": 1,
              "ieee_address": "0x00124b0031df1e9f",
              "type": "endpoint"
            }
          },
          {
            "cluster": "haElectricalMeasurement",
            "target": {
              "endpoint": 1,
              "ieee_address": "0x00124b0031df1e9f",
              "type": "endpoint"
            }
          },
          {
            "cluster": "seMetering",
            "target": {
              "endpoint": 1,
              "ieee_address": "0x00124b0031df1e9f",
              "type": "endpoint"
            }
          }
        ],
        "clusters": {
          "input": [
            "genGroups",
            "genScenes",
            "genOnOff",
            "haElectricalMeasurement",
            "seMetering"
          ],
          "output": []
        },
        "configured_reportings": [
          {
            "attribute": "onOff",
            "cluster": "genOnOff",
            "maximum_report_interval": 65000,
            "minimum_report_interval": 0,
            "reportable_change": 1
          },
          {
            "attribute": "activePower",
            "cluster": "haElectricalMeasurement",
            "maximum_report_interval": 65000,
            "minimum_report_interval": 10,
            "reportable_change": 6
          },
          {
            "attribute": "rmsCurrent",
            "cluster": "haElectricalMeasurement",
            "maximum_report_interval": 65000,
            "minimum_report_interval": 10,
            "reportable_change": 60
          },
          {
            "attribute": "acFrequency",
            "cluster": "haElectricalMeasurement",
            "maximum_report_interval": 65000,
            "minimum_report_interval": 10,
            "reportable_change": 125
          },
          {
            "attribute": "rmsVoltage",
            "cluster": "haElectricalMeasurement",
            "maximum_report_interval": 65000,
            "minimum_report_interval": 10,
            "reportable_change": 625
          },
          {
            "attribute": "currentSummDelivered",
            "cluster": "seMetering",
            "maximum_report_interval": 65000,
            "minimum_report_interval": 10,
            "reportable_change": 125000
          }
        ],
        "name": "2",
        "scenes": []
      },
      "239": {
        "bindings": [],
        "clusters": {
          "input": [
            "shellyRPCCluster",
            "shellyWiFiSetupCluster"
          ],
          "output": []
        },
        "configured_reportings": [],
        "scenes": []
      },
      "242": {
        "bindings": [],
        "clusters": {
          "input": [],
          "output": [
            "greenPower"
          ]
        },
        "configured_reportings": [],
        "scenes": []
      },
      "3": {
        "bindings": [
          {
            "cluster": "genOnOff",
            "target": {
              "endpoint": 1,
              "ieee_address": "0x00124b0031df1e9f",
              "type": "endpoint"
            }
          },
          {
            "cluster": "haElectricalMeasurement",
            "target": {
              "endpoint": 1,
              "ieee_address": "0x00124b0031df1e9f",
              "type": "endpoint"
            }
          },
          {
            "cluster": "seMetering",
            "target": {
              "endpoint": 1,
              "ieee_address": "0x00124b0031df1e9f",
              "type": "endpoint"
            }
          }
        ],
        "clusters": {
          "input": [
            "genGroups",
            "genScenes",
            "genOnOff",
            "haElectricalMeasurement",
            "seMetering"
          ],
          "output": []
        },
        "configured_reportings": [
          {
            "attribute": "onOff",
            "cluster": "genOnOff",
            "maximum_report_interval": 65000,
            "minimum_report_interval": 0,
            "reportable_change": 1
          },
          {
            "attribute": "activePower",
            "cluster": "haElectricalMeasurement",
            "maximum_report_interval": 65000,
            "minimum_report_interval": 10,
            "reportable_change": 6
          },
          {
            "attribute": "rmsCurrent",
            "cluster": "haElectricalMeasurement",
            "maximum_report_interval": 65000,
            "minimum_report_interval": 10,
            "reportable_change": 60
          },
          {
            "attribute": "acFrequency",
            "cluster": "haElectricalMeasurement",
            "maximum_report_interval": 65000,
            "minimum_report_interval": 10,
            "reportable_change": 125
          },
          {
            "attribute": "rmsVoltage",
            "cluster": "haElectricalMeasurement",
            "maximum_report_interval": 65000,
            "minimum_report_interval": 10,
            "reportable_change": 625
          },
          {
            "attribute": "currentSummDelivered",
            "cluster": "seMetering",
            "maximum_report_interval": 65000,
            "minimum_report_interval": 10,
            "reportable_change": 125000
          }
        ],
        "name": "3",
        "scenes": []
      },
      "4": {
        "bindings": [
          {
            "cluster": "genOnOff",
            "target": {
              "endpoint": 1,
              "ieee_address": "0x00124b0031df1e9f",
              "type": "endpoint"
            }
          },
          {
            "cluster": "haElectricalMeasurement",
            "target": {
              "endpoint": 1,
              "ieee_address": "0x00124b0031df1e9f",
              "type": "endpoint"
            }
          },
          {
            "cluster": "seMetering",
            "target": {
              "endpoint": 1,
              "ieee_address": "0x00124b0031df1e9f",
              "type": "endpoint"
            }
          }
        ],
        "clusters": {
          "input": [
            "genGroups",
            "genScenes",
            "genOnOff",
            "haElectricalMeasurement",
            "seMetering"
          ],
          "output": []
        },
        "configured_reportings": [
          {
            "attribute": "onOff",
            "cluster": "genOnOff",
            "maximum_report_interval": 65000,
            "minimum_report_interval": 0,
            "reportable_change": 1
          },
          {
            "attribute": "activePower",
            "cluster": "haElectricalMeasurement",
            "maximum_report_interval": 65000,
            "minimum_report_interval": 10,
            "reportable_change": 6
          },
          {
            "attribute": "rmsCurrent",
            "cluster": "haElectricalMeasurement",
            "maximum_report_interval": 65000,
            "minimum_report_interval": 10,
            "reportable_change": 60
          },
          {
            "attribute": "acFrequency",
            "cluster": "haElectricalMeasurement",
            "maximum_report_interval": 65000,
            "minimum_report_interval": 10,
            "reportable_change": 125
          },
          {
            "attribute": "rmsVoltage",
            "cluster": "haElectricalMeasurement",
            "maximum_report_interval": 65000,
            "minimum_report_interval": 10,
            "reportable_change": 625
          },
          {
            "attribute": "currentSummDelivered",
            "cluster": "seMetering",
            "maximum_report_interval": 65000,
            "minimum_report_interval": 10,
            "reportable_change": 125000
          }
        ],
        "name": "4",
        "scenes": []
      }
    },
    "friendly_name": "plug/shelly",
    "ieee_address": "0xd885acfffeeb16a0",
    "interview_completed": true,
    "interview_state": "SUCCESSFUL",
    "interviewing": false,
    "manufacturer": "Shelly",
    "model_id": "Power Strip",
    "network_address": 21918,
    "power_source": "Mains (single phase)",
    "supported": true,
    "type": "Router"
  },
  {
    "date_code": "20230908",
    "definition": {
      "description": "Wireless button",
      "exposes": [
        {
          "access": 5,
          "category": "diagnostic",
          "description": "Remaining battery in %",
          "label": "Battery",
          "name": "battery",
          "property": "battery",
          "type": "numeric",
          "unit": "%",
          "value_max": 100,
          "value_min": 0
        },
        {
          "access": 5,
          "category": "diagnostic",
          "description": "Reported battery voltage in millivolts",
          "label": "Voltage",
          "name": "voltage",
          "property": "voltage",
          "type": "numeric",
          "unit": "mV"
        },
        {
          "access": 1,
          "category": "diagnostic",
          "description": "Triggered action (e.g. a button click)",
          "label": "Action",
          "name": "action",
          "property": "action",
          "type": "enum",
          "values": [
            "single",
            "double",
            "long"
          ]
        },
        {
          "access": 1,
          "category": "diagnostic",
          "description": "Link quality (signal strength)",
          "label": "Linkquality",
          "name": "linkquality",
          "property": "linkquality",
          "type": "numeric",
          "unit": "lqi",
          "value_max": 255,
          "value_min": 0
        }
      ],
      "model": "SNZB-01P",
      "options": [],
      "source": "native",
      "supports_ota": true,
      "vendor": "SONOFF",
      "version": "0.0.0"
    },
    "disabled": false,
    "endpoints": {
      "1": {
        "bindings": [
          {
            "cluster": "genPollCtrl",
            "target": {
              "endpoint": 1,
              "ieee_address": "0x00124b0031df1e9f",
              "type": "endpoint"
            }
          },
          {
            "cluster": "genOnOff",
            "target": {
              "endpoint": 1,
              "ieee_address": "0x00124b0031df1e9f",
              "type": "endpoint"
            }
          },
          {
            "cluster": "genPowerCfg",
            "target": {
              "endpoint": 1,
              "ieee_address": "0x00124b0031df1e9f",
              "type": "endpoint"
            }
          }
        ],
        "clusters": {
          "input": [
            "genBasic",
            "genPowerCfg",
            "genIdentify",
            "genPollCtrl",
            "manuSpecificAmazonWWAH"
          ],
          "output": [
            "genIdentify",
            "genOnOff",
            "genOta"
          ]
        },
        "configured_reportings": [
          {
            "attribute": "batteryPercentageRemaining",
            "cluster": "genPowerCfg",
            "maximum_report_interval": 7200,
            "minimum_report_interval": 3600,
            "reportable_change": 0
          },
          {
            "attribute": "batteryVoltage",
            "cluster": "genPowerCfg",
            "maximum_report_interval": 7200,
            "minimum_report_interval": 3600,
            "reportable_change": 0
          }
        ],
        "scenes": []
      }
    },
    "friendly_name": "button/other",
    "ieee_address": "0xb48931fffe3b3624",
    "interview_completed": true,
    "interview_state": "SUCCESSFUL",
    "interviewing": false,
    "manufacturer": "eWeLink",
    "model_id": "SNZB-01P",
    "network_address": 52010,
    "power_source": "Battery",
    "software_build_id": "2.2.0",
    "supported": true,
    "type": "EndDevice"
  }
]
"""

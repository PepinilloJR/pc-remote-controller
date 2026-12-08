import AsyncStorage from "@react-native-async-storage/async-storage";
import { useEffect, useState } from "react";
import { View, Text } from "react-native";
import { configurationStyle } from "../styles/styles";
import { SimpleTrackSlider } from "../Components/TrackSlider";
export async function loadConfig() {
    // creates a new default config or uses the existing one

    const config = await AsyncStorage.getItem("configuration")
    if (!config) {
        const configJson = JSON.stringify(defaultConfig);
        AsyncStorage.setItem("configuration", configJson)
        const configObject = JSON.parse(configJson)
        return configObject
    } else {
        const configObject = JSON.parse(config)
        return configObject
    }
}


export async function setConfig(newConfig) {
    AsyncStorage.mergeItem("configuration", JSON.stringify(newConfig))
}

export const defaultConfig = {
    mouseAcceleration: 0.2
}



export function ConfigMenu() {

    const [configuration, setConfiguration] = useState()

    const updateSensitivity = async (value) => {
        const nextConfig = {
            ...configuration,
            mouseAcceleration: value,
        };
        setConfiguration(nextConfig)

        setConfig(nextConfig)
        const lol = loadConfig()
        console.log(await lol)
    };

    useEffect(() => {
        const loadConfiguration = async () => {
            const config = await loadConfig()

            setConfiguration(config)
        }

        loadConfiguration()
    }, [])

    return (
        <View style={configurationStyle.container}>
            <Text style={configurationStyle.title}>Configuration</Text>

            <View style={configurationStyle.option}>
                <View style={configurationStyle.header}>
                    <Text style={configurationStyle.label}>Mouse Acceleration</Text>
                    <Text style={configurationStyle.value}>
                        {configuration?.mouseAcceleration?.toFixed(2)}
                    </Text>
                </View>

            </View>
            <SimpleTrackSlider
                value={configuration?.mouseAcceleration}
                minimumValue={0}
                maximumValue={1}
                step={0.01}
                onChangeComplete={updateSensitivity}
            >

            </SimpleTrackSlider>
            <View>

            </View>
        </View>
    );
}


/*
                <Slider
                    style={configurationStyle.slider}
                    minimumValue={0}
                    maximumValue={1}
                    step={0.01}
                    value={configuration?.mouseAcceleration}
                    onValueChange={updateSensitivity}
                    minimumTrackTintColor="#6366f1"
                    maximumTrackTintColor="#333333"
                    thumbTintColor="#ffffff"
                />
                */
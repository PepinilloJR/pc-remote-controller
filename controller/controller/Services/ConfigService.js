import AsyncStorage from "@react-native-async-storage/async-storage";
import { sendMessage } from "./ControllerService";

export async function loadConfig() {
    // creates a new default config or uses the existing one

    const config = await AsyncStorage.getItem("configuration")
    if (!config) {
        const configJson = JSON.stringify(defaultConfig);
        AsyncStorage.setItem("configuration", configJson)
        return defaultConfig
    } else { 
        const configuration = JSON.parse(config)
        return configuration

    }
}

export async function sendConfig() {
    const message = await loadConfig()
    sendMessage(message)
}

export async function setConfig(newConfig) {
    AsyncStorage.mergeItem("configuration", JSON.stringify(newConfig))
}

export const defaultConfig = {
    mouseAcceleration: 0.1
}
import { StatusBar } from 'expo-status-bar';
import { StyleSheet, Text, View, Button, TouchableOpacity } from 'react-native';
import { MouseController } from './Components/MouseController';
import { KeyboardController } from './Components/KeyboardController';
import { CommonController } from './Components/CommonController';
import { VolumeController } from './Components/VolumeController';
import { useState } from 'react';
import { ConnectMenu } from './Services/ConnectService';
import { DangerousController } from './Components/DangerousController';
import { interfaz } from './styles/styles';
import { ConfigMenu } from './Services/ConfigService';
import { Feather } from '@expo/vector-icons';
import 'expo-font'
export default function App() {

  const [connected, setConnected] = useState(false)
  const [setup, setSetup] = useState(false)

  return (
    connected ?
      <View style={styles.container}>
        <MouseController></MouseController>
        <KeyboardController></KeyboardController>
        <CommonController></CommonController>
        <VolumeController></VolumeController>
        <DangerousController setConnected={setConnected}></DangerousController>
        <StatusBar style="auto" />
      </View>
      :
      <View>
        <View style={interfaz.configButtonContainer}>
          <TouchableOpacity style={interfaz.configButton} onPress={() => { setSetup(!setup) }}>
            <Feather name="menu" size={50} color="#ffffffff" />
          </TouchableOpacity>
        </View>
        {!setup ?
          <ConnectMenu key={"connectMenu"} setConnected={setConnected}></ConnectMenu>
          :
          <ConfigMenu key={"configMenu"}></ConfigMenu>
        }
      </View>
  );
}



const styles = StyleSheet.create({
  container: {
    flex: 1,
    backgroundColor: '#fff',
    alignItems: 'center',
    justifyContent: 'center',
  },
});

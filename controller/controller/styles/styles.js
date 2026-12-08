import { StyleSheet } from 'react-native';

export const botoneras = StyleSheet.create({
    container: {
        flex: 1,
        position: 'absolute',
        width: 300,
        height: 80,
        backgroundColor: '#fff',

        alignItems: 'center'
    },

    buttonRow: {
        flex: 1,
        width: '100%',
        flexDirection: "row",

    },


    buttonRowSeparated: {
        flex: 1,
        width: '110%',
        flexDirection: "row",
        justifyContent: 'space-between',

    },

    buttonSeparated: {
        width: '30%',
        backgroundColor: "#969696ff",
        borderCurve: "circular",
        borderRadius: 25,

        justifyContent: 'center',
    },

    button: {
        flex: 1,
        backgroundColor: "#969696ff",
        borderCurve: "circular",
        borderRadius: 25,
        justifyContent: 'center',
        margin: 2
    },


    buttonText: {
        width: "100%",
        textAlign: 'center'
    }
});

export const interfaz = StyleSheet.create({
    container: {
        flex: 0,
        width: '100%',
        height: '95%',
        backgroundColor: '#fff',
        alignItems: 'center',
        justifyContent: 'flex-start',
        paddingTop: '10%'
    },

    textoView: {
        backgroundColor: '#fff',
        width: '100%',
        justifyContent: 'center',
        margin: 5
    },

    texto: {
        textAlign: 'center',
        color: '#000',
        fontSize: 25
    },

    input: {
        borderColor: 'gray',
        color: '#000',

        borderWidth: 1,
        width: '80%',
        height: 50,
        margin: 20,
        padding: 10
    },

    button: {
        width: '60%',
        backgroundColor: '#568cffff',
    },

    configButton: {
        backgroundColor: '#18181b',
        width: 'auto',
        marginLeft: "2%"
    },

    configButtonText: {
        color: '#000000ff',
    },

    configButtonContainer: {
        flex: 0,
        flexDirection: 'column',
        alignItems: 'flex-start',
        justifyContent: 'center',
        backgroundColor: '#18181b',
        height: '10%',
        paddingTop: '10%',
        width: '100%'
    },

    configButtonIcon: {
        backgroundColor: "red"
    }

});

export const joystick = StyleSheet.create({
    container: {
        position: "relative",
        top: "-25%",
        width: 200,
        height: 200,
        backgroundColor: "white",
        borderColor: "gray",
        borderWidth: 2,
        borderRadius: 360,
        alignItems: "center",
        justifyContent: "center"
    },
    stick: {
        position: 'relative',
        width: "50%",
        height: "50%",
        backgroundColor: "gray",
        borderRadius: 360
    }
})


export const configurationStyle = StyleSheet.create({
    container: {
        padding: 20,
        backgroundColor: '#18181b',
        width: "100%",
        height: "100%"
    },
    title: {
        color: '#ffffff',
        fontSize: 20,
        fontWeight: 'bold',
        marginBottom: 24,
    },
    option: {
        gap: 12,
    },
    header: {
        flexDirection: 'row',
        justifyContent: 'space-between',
        alignItems: 'center',
    },
    label: {
        color: '#e4e4e7',
        fontSize: 15,
        width: '80%',
    },
    value: {
        color: '#a5b4fc',
        fontSize: 14,
        fontWeight: 'bold',
    },
    slider: {
        width: '100%',
        height: 40,
    },
});
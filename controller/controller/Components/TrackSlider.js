
import {StyleSheet } from 'react-native';
import { useState } from 'react';
import { Pressable, View } from 'react-native';

export function SimpleTrackSlider({
    value = 0.2,
    minimumValue = 0,
    maximumValue = 1,
    step = 0.05,
    onChangeComplete,
    minimumTrackTintColor = "#6366f1",
    maximumTrackTintColor = "#333333",
    thumbTintColor = "#ffffff",
}) {
    const [trackWidth, setTrackWidth] = useState(0);
    const span = maximumValue - minimumValue || 1;
    const progress = Math.min(1, Math.max(0, (value - minimumValue) / span));

    const handlePress = (evt) => {
        if (!trackWidth) return;
        const ratio = Math.min(1, Math.max(0, evt.nativeEvent.locationX / trackWidth));
        const raw = minimumValue + ratio * span;
        const stepped = Math.round(raw / step) * step;
        const clamped = Number(Math.min(maximumValue, Math.max(minimumValue, stepped)).toFixed(2));
        onChangeComplete?.(clamped);
    };

    return (
        <Pressable
            onLayout={(e) => setTrackWidth(e.nativeEvent.layout.width)}
            onPress={handlePress}
            style={sliderStyles.wrapper}
        >
            <View style={[sliderStyles.track, { backgroundColor: maximumTrackTintColor }]}>
                <View
                    style={[
                        sliderStyles.fill,
                        { width: `${progress * 100}%`, backgroundColor: minimumTrackTintColor },
                    ]}
                />
            </View>
            <View
                style={[
                    sliderStyles.thumb,
                    { left: `${progress * 100}%`, backgroundColor: thumbTintColor },
                ]}
            />
        </Pressable>
    );
}

const sliderStyles = StyleSheet.create({
    wrapper: {
        height: 36,
        justifyContent: "center",
        width: "100%",
    },
    track: {
        height: 6,
        borderRadius: 3,
        overflow: "hidden",
        width: "100%",
    },
    fill: {
        height: "100%",
    },
    thumb: {
        position: "absolute",
        width: 20,
        height: 20,
        borderRadius: 10,
        marginLeft: -10,
    },
});
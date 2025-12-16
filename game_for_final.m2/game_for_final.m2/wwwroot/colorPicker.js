window.createColorWheel = function (elementId, dotNetObjRef, defaultColor) {
    const colorPicker = new iro.ColorPicker("#" + elementId, {
        width: 160,
        color: defaultColor,
        borderWidth: 1,
        borderColor: "#888"
    });

    colorPicker.on("color:change", function (color) {
        dotNetObjRef.invokeMethodAsync("UpdateColor", color.hexString);
    });
};

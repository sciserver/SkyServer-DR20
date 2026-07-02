let buttonsShifted = false;
mydebug = true;

function getDimensions() {
    const chartWrapper = document.getElementById("chart-wrapper");
    //width = Math.ceil($(chartWrapper).width());
    //height = Math.ceil($(chartWrapper).height());
    width = getWidth();
    height = getHeight();
    return { width: width, height: height };
}

function popup() {
    let s = PRINTCHARTURL + qstring() + "GI";
    let w = window.open(s, "_blank", "width=700,height=840,resizable=yes,scrollbars=auto,menubar=yes");
    w.focus();
}

function qstring() {
    setDimensions();
    let s = `?ra=${getRa()}&dec=${getDec()}`;
    s += `&scale=${getScale()}&width=${getWidth(width)}`;
    s += `&height=${getHeight(height)}&opt=${document.getElementById("opt").value}`;
    return s;
}


/* finding chart specific initialization, empty for now but need for
 * compatibilty with sharedVisual.js
 * */
function init() { }



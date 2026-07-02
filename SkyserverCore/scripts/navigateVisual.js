// bsouter window.onorientationchange is deprecated. window 
// orientation and size changes are dealt with by most browsers natively.
/**
 * window.onorientationchange = function () {
 * viewport = document.querySelector("meta[name=viewport]");
 * if (window.orientation === 90 || window.orientation === -90) {
 * viewport.setAttribute('content', 'width=device-width; initial-scale=1.0; user-scalable=1');
 * } else {
 * viewport.setAttribute('content', 'width=device-width; initial-scale=0.75; user-scalable=0');
 * }
 * };
 */

function getDimensions() {
    const naviWrapper = document.getElementById("navi-wrapper");
    width = Math.ceil($(naviWrapper).width()) * 2;
    height = Math.ceil($(naviWrapper).height()) * 2;
    return { width: width, height: height };
}

function hideCards(x) {
    if (x.matches) { // If media query matches
        $('#navigate #optCards .card.card-collapse-lg>.collapse').collapse('hide');
        $('#famousplaces.card.card-collapse-lg>.collapse').collapse('hide');
    } else {
        $('#navigate #optCards .card.card-collapse-lg>.collapse').collapse('show');
        $('#famousplaces.card.card-collapse-lg>.collapse').collapse('show');
    }
}

function init() {
    // Initialize the Canvas
    initCanvas();

    // Hide/show option cards for lg screens
    var x = window.matchMedia("(max-width: 992px)")

    hideCards(x) // Call listener function at run time
    x.addListener(hideCards) // Attach listener function on state changes

}

// Overloaded from sharedVisual.js bsouter 06/03/21
function qstringnavi() {
    setDimensions();
    const maxwidth = 720;
    const maxheight = 720;
    let s = `?ra=${getRa()}&dec=${getDec()}`;
    s += `&scale=${getScale()}&width=${maxwidth}`;
    s += `&height=${maxheight}&opt=${document.getElementById("opt").value}`;
    //console.log(s);
    return s;
}

function popup() {
    let s = PRINTCHARTURL + qstringnavi() + "GI";
    console.log(s);
    let w = window.open(s, "_blank", "width=700,height=840,resizable=yes,scrollbars=auto,menubar=yes");
    w.focus();
}


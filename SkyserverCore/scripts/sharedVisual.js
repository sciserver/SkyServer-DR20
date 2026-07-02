mydebug = true;

// max image width 2048 - min padding + side bar (250)
let width = 1998;
// max image height 2048 - min navbar space (144)
let height = 1904;

var slider = document.getElementById("myRange");
slider = slider == null ? {} : slider;


function resolveName(name, resolverUrl, callbackUrl) {
    $.ajax({
        type: "GET",
        url: resolverUrl + "?name=" + name,
        success: function (response) {
            if (response.indexOf("Error:") == 0) {
                alert(response);
            }
            else {
                var s = response.split('\n');
                window.location = callbackUrl + '?name=' +name + '&ra=' + s[1].substring(4) + '&dec=' + s[2].substring(5);
                //location.href = url + '?ra=' + s[1].substring(4) + '&dec=' + s[2].substring(5);
            }
        },
        error: function (err) {
            alert("Error: Could not resolve name.");
        }
    });
}


function initParams(def) {
    if (def === "0") {	// the opt came from the caller, set the checkboxes
        setoptstr(0);
    }
    slider.value = INITSCALE;
    if (document.getElementById('ra') !== null) document.getElementById('ra').value = INITRA;
    if (document.getElementById('dec') !== null) document.getElementById('dec').value = INITDEC;
    if (document.getElementById('scale') !== null) document.getElementById('scale').value = INITSCALE;
    if (document.getElementById('width') !== null) document.getElementById('width').value = INITWIDTH;
    if (document.getElementById('height') !== null) document.getElementById('height').value = INITHEIGHT;
    setDimensions();
}

/**
 * bsouter
function init() {
    //// Initialize the Canvas
    //initCanvas();

    //// Hide/show option cards for lg screens
    //var x = window.matchMedia("(max-width: 992px)")

    //hideCards(x) // Call listener function at run time
    //x.addListener(hideCards) // Attach listener function on state changes

}
 * */

/**
 * bsouter
function getDimensions() {
    const chartWrapper = document.getElementById("chart-wrapper");
    //width = Math.ceil($(chartWrapper).width());
    //height = Math.ceil($(chartWrapper).height());
    width = getWidth();
    height = getHeight();
    return { width: width, height: height };
}
 * */

function setDimensions() {
    let dim = getDimensions();
    width = dim.width;
    height = dim.height;
}

function adjustButtons() {
    if ((!buttonsShifted) && document.getElementById("Label").checked) {
        document.getElementById("controls").style.bottom = '-60px';
        buttonsShifted = true;
    } else if (buttonsShifted && !document.getElementById("Label").checked) {
        document.getElementById("controls").style.bottom = '0px';
        buttonsShifted = false;
    }
}

function qstring() {
    setDimensions();
    let s = `?ra=${getRa()}&dec=${getDec()}`;
    s += `&scale=${getScale()}&width=${width}`;
    if (document.getElementById("opt") != null)
        s += `&height=${height}&opt=${document.getElementById("opt").value}`;
    let query = document.getElementById("markquery")
    if (query != null && query.value != "")
        s += '&query=' + query.value;
    return s;
}

function appendToImageUrl() {
    setDimensions();
    var s = IMAGEJPEGURL + qstring();
    console.log(s);
    return s;
}

function getImage() {

    // Update label coordinates in canvasState. canvasState object loaded in showCanvas.js
    if (typeof canvasState !== 'undefined') {
        canvasState.selObjLabel.raDec.ra = document.getElementById('ra').value;
        canvasState.selObjLabel.raDec.dec = document.getElementById('dec').value;
        canvasState.showNearest({ ra: canvasState.selObjLabel.raDec.ra, dec: canvasState.selObjLabel.raDec.dec});
    }

    if (document.getElementById('chart-image') != null)
        document.getElementById('chart-image').src = appendToImageUrl();
    if (document.getElementById('spinner') != null)
        document.getElementById('spinner').style.display = 'block';
}

$(window).resize(function () {
    getImage();

});

/* redraws the canvas image when the image src is changed */
$("img.chart-image").on('load', function () {
    document.getElementById('spinner').style.display = 'none';
});

// Update the current slider value (each time you drag the slider handle)
slider.oninput = function () {
    setZoombar(this.value);
}

// This is the function that initializes all other functions on this page. 
// I.e.for Navigate, init calls initCanvas. Script called in _NavigateLayout.cshtml
$(document).ready(function () {
    initParams('0');
    init();
    getImage();
});

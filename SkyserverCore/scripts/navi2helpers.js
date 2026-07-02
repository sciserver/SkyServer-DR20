


function getDimensions() {
    let width = 0;
    let height = 0;
    if (document.getElementById('map') != null) {
        width = document.getElementById('map').offsetWidth;
        height = document.getElementById('map').offsetHeight;
    }
    return { width, height };
}

function setDimensions() {
    let dim = getDimensions();
    width = dim.width;
    height = dim.height;
}


// Overloaded from sharedVisual.js bsouter 06/03/21
function qstringnavi() {
    setDimensions();
    const maxwidth = 720;
    const maxheight = 720;
    const ra = parseFloat(document.getElementById("ra").value);
    const dec = parseFloat(document.getElementById("dec").value);
    const scale = parseFloat(document.getElementById("scale").value);
    let s = `?ra=${ra}&dec=${dec}`;
    s += `&scale=${scale}&width=${maxwidth}`;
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


function setTextLineCSS(isInverted) {
    const offYellow = "rgb(255, 255, 153)"
    const green = "rgb(0, 255, 0)";
    const black = "rgb(0, 0, 0)";

    // if the current is default, then change to inverted
    //const isDefault = $("p.selectedLocation").css("color") == offYellow;
    const textColor = isInverted ? black : offYellow;
    $("p.selectedLocation").css("color", textColor);
    $("#navigate p.label").css("color", textColor);

    const boxColor = `1px solid ${isInverted ? black : green}`;
    $("div.selectedLocation").css("border", boxColor);

    const scaleBorder = `1px solid ${isInverted ? black : green}`;
    const scaleBackground = isInverted ? "rgba(255, 255, 255, 0.5)" : "rgba(0, 0, 0, 0.5)";
    $(".leaflet-control-scale-line").css("border", scaleBorder);
    $(".leaflet-control-scale-line").css("border-top", "none");
    $(".leaflet-control-scale-line").css("background", scaleBackground);
    $(".leaflet-control-scale-line").css("color", textColor);

    $("line.grid").css("stroke", isInverted ? black : green);
}


function setoptions(t, c) {
    if (document.getElementById('opt') != null && document.getElementById('opt').value != null) {
        var o = document.getElementById('opt').value;
        console.log("setoptions: " + o, o.indexOf("I"));

        if (o.indexOf('X') !== -1 && (c === 'O' || c === 'B' || c === 'F' || c === 'M' || c === 'Q')) {
        } else {
            var r = new RegExp(c);
            if (t.checked && o.indexOf(c) === -1) o += c;
            if (!t.checked) {
                var n = o.indexOf(c);
                if (n > -1) o = o.substring(0, n) + o.substring(n + 1);
            }
            document.getElementById('opt').value = o;
            opt = o
            navi.options.urlOptions = opt;
            navi.redraw();
            setTextLineCSS(opt.indexOf("I") !== -1);

            setTextLineCSS(o.indexOf("I") !== -1);
        }
    }
};

function setImageSource(c) {

    let o = document.getElementById('opt').value;
    if (c == 'Z' && o.indexOf('X') != -1) {
        o = o.replace('X', '');
        document.getElementById('twomass').checked = false;
    }
    else if (c == 'X' && o.indexOf('X') == -1) {
        o += c;
        document.getElementById('sdss').checked = false;
    }
    document.getElementById('opt').value = o;
    opt = o
    navi.options.urlOptions = opt;
    navi.redraw();
}


function setRa() {
    var s_ra = String(document.getElementById('ra').value);
    var v;

    if (s_ra.lastIndexOf(":") > -1) {
        //if value contains ":" assume hours, minutes, seconds: change to decimal.
        // not needed bc navi only accepting decimal values
        v = fmt(hms2deg(s_ra, ':'), 10, 5);

    } else {
        // if value contains space, assume hours, minutes, seconds: change to decimal.
        // not needed bc navi only accepting decimal values
        if (s_ra.search(/\d \d/) > -1) {
            v = fmt(hms2deg(s_ra, ' '), 10, 5);
        } else {
            v = parseFloat(s_ra);
            if (isNaN(v)) {
                return false;
                //v = 180.0;
            }

            v = v % 360;
            if (v < 0) v += 360;
            if (s_ra.includes(".")) {
                v = String(v).split(".")[0] + "." + s_ra.split(".")[1]
            }
        }
    }
    document.getElementById('ra').value = v;
    //return false;
}

function setDec() {
    var s_dec = String(document.getElementById('dec').value);
    var v;
    if (s_dec.lastIndexOf(":") > -1) {
        v = fmt(dms2deg(s_dec, ':'), 10, 5);
    } else {
        if (s_dec.search(/\d \d/) > -1) {
            v = fmt(dms2deg(s_dec, ' '), 10, 5);
        } else {
            v = parseFloat(s_dec);
            if (isNaN(v)) {
                return false;
                //v = 0.0;
            }
            var OldRa = parseFloat(document.getElementById('ra').value);
            if (v < -90 || v > 90) {
                v = v % 360;					// brings dec within the circle
                if (v < 0) {
                    v = v + 360;     // only allows positive dec values
                }
                if (v > 90 & v < 270) { // if dec is at the other side of the poles
                    document.getElementById('ra').value = (OldRa + 180) % 360; // go 1/2 way around the globe
                    v = 180 - v;
                }
                if (v >= 270) { // if dec is at this side from the south pole
                    v = v - 360;
                }
            }
            if (s_dec.includes(".")) {
                v = String(v).split(".")[0] + "." + s_dec.split(".")[1]
            }
        }
    }
    document.getElementById('dec').value = v;
    return false;
}


function showNearest(ra, dec, scale) {
    const infoURL = NEARESTINFOURL + `ra=${ra}&dec=${dec}&scale=${(0.25 * scale)}&radius=0.2&format=json`;
    const closeUpImg = document.getElementById("near");
    let fillPromise = $.getJSON(infoURL, fillTable);
    function fillTable(data) {
        const info = data[0].Rows[0];
        // Fill the info table with values for this object
        $.each(info, function (key, val) {
            key += "Near"
            const cell = document.getElementById(key);
            if (cell) {
                cell.innerHTML = val;
            }
        });
    }

    $.when(fillPromise).fail(
        function getSpecObjId(data) {
            console.log(data);
        }
    )

    $.when(fillPromise).done(
        function getSpecObjId(data) {

            // bsouter 5/27/21 Not every click gets an object.
            // objId should not be a const.
            // None of these values that are being assigned from variables should be constants. why?
            if (typeof data[0].Rows[0] === "undefined") {
                objId = -1;
                $('#near').addClass("d-none");
                $('#objIdLabel').text("No objects within 0.2 arcmin");
                $('#objIdLabel').css("color", "red");
                document.getElementById("spec").style.display = "none";
                document.getElementById("specdashLink").style.display = "none";
                //hide data table
                $('#neartable').addClass("d-none");

                //quicklook
                $('#quicklooklink').removeAttr('href');

                //explore
                $('#explorelink').removeAttr('href');

                //savebook
                $('#saveBookLink').removeAttr('href');

            } else {

                $('#near').removeClass("d-none");
                closeUpImg.src = NEARESTURL + `ra=${data[0].Rows[0]['ra']}&dec=${data[0].Rows[0]['dec']}&scale=${(0.25 * scale)}&radius=0.2&format=json`;


                objId = data[0].Rows[0]['objId'];
                $('#objIdLabel').text(objId);
                $('#objIdLabel').css("color", "green");

                //show data table
                $('#neartable').removeClass("d-none");

                //quicklook
                quickUrl = QUICKLOOKBASEURL + "?objId=" + objId;
                $('#quicklooklink').attr('href', quickUrl);

                //explore
                exploreUrl = EXPLOREBASEURL + "?objId=" + objId;
                $('#explorelink').attr('href', exploreUrl);

                //savebook
                savebookUrl = NOTEBOOKURL + "?add=" + objId;
                //$('#saveBookLink').attr('href', savebookUrl);
                SAVETONOTEBOOKLINK = NOTEBOOKURL + "?add=" + objId;

                //spectra
                specUrl = METADATAURL + "?format=json&query=nearestspecobjid&objid=" + objId;

                $.getJSON(specUrl, function (data) {

                    // bsouter 052721 Not every object has a spectra.
                    specObjId = data[0].Rows[0]['specObjId'];

                    document.getElementById("SpecObjId").value = specObjId;
                    if (specObjId) {
                        url = OBJECTURL + "?spec=" + specObjId + "&format=json&query=SpecById&TaskName=Skyserver.SpecById";
                        $.getJSON(url, function (data) {
                            debugger;
                            img = data[0].Rows[0]["img"];
                            let img_base64_val = hexToBase64(img.replace("0x", ""));
                            specImgSrc = "data:image/png;base64, " + img_base64_val;
                            document.getElementById("spec").src = specImgSrc;
                            document.getElementById("spec").style.display = "block";
                            document.getElementById("spec").onclick = function () {
                                //if (mydebug) console.log("clicked");
                                document.getElementById("specModal").src = specImgSrc;
                                $('#imgModal').show();
                            }
                        });
                        document.getElementById('specdashLink').href = "http://specdash.idies.jhu.edu/?catalog=sdss&specid=" + specObjId;
                        document.getElementById('specdashLink').style.display = "block";
                    } else {

                        document.getElementById("spec").style.display = "none";
                        document.getElementById("specdashLink").style.display = "none";
                    }
                });
            }
        }
    );
}

function hexToBase64(str) {
    var bString = "";
    for (var i = 0; i < str.length; i += 2) {
        bString += String.fromCharCode(parseInt(str.substr(i, 2), 16));
    }
    return btoa(bString);
}


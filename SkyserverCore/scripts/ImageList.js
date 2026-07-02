function loadImageListTable(sqlText, scale, opt) {
    var removedLineBreak = sqlText.replace(/(&#xA;|\n|\t)/gm, " ");
    console.log(removedLineBreak)
    var result = removedLineBreak.split(" ");
    console.log(result)

    var hasName = true;
    var firstLine = sqlText.split("\n");
    if (firstLine.length > 0) {
        var items = firstLine[0].trim().split(/\s+|\t/)
        if (items.length > 0) {
            if (items.length == 3) {
                hasName = true
            } else {
                hasName = false
            }
        }
    }

    var newArray = [];
    for (var i = 0; i < result.length; i++) {
        if (result[i] !== "" && result[i] !== "name" && result[i] !== "ra" && result[i] !== "dec") {
            newArray.push(result[i]);
        }
    }

    var finalArray = [];
    var table = document.createElement("table");
    table.style.width = '100%';
    table.style.border = '1px solide black';
    var ra, dec, name
    for (var j = 0; j < newArray.length; j = j + 3) {
        if (hasName) {
            name = newArray[j]
            ra = newArray[j + 1]
            dec = newArray[j + 2]
        } else {
            ra = newArray[j]
            dec = newArray[j + 1]
        }
        var imagesrc = IMAGEJPEGURL + `?TaskName=SkyServer.Chart.List&ra=${ra}&dec=${dec}&scale=${scale}&width=120&height=120&opt=${opt}`;
        var navUrl = "../VisualTools/navi" + `?ra=${ra}&dec=${dec}&scale=${(scale / 2)}&width=120&height=120&opt=${opt}`;
        finalArray.push('<span>'+name+'</span></br><a href=' + navUrl + '><img src=' + imagesrc + '></a>');
    }
    var tableData = [];
    for (var k = 0; k < finalArray.length; k = k + 5) {
        var first = finalArray[k] ? finalArray[k] : null;
        var second = finalArray[k + 1] ? finalArray[k + 1] : null;
        var third = finalArray[k + 2] ? finalArray[k + 2] : null;
        var fourth = finalArray[k + 3] ? finalArray[k + 3] : null;
        var fifth = finalArray[k + 4] ? finalArray[k + 4] : null;

        tableData.push({ 0: first, 1: second, 2: third, 3: fourth, 4: fifth });
    }
    createImageListTable(tableData);
    return newArray;
}
function createImageListTable(tableData) {
    if ($.fn.dataTable.isDataTable('#imageListTable')) { // trying to refresh the table
        const table = $('#imageListTable').DataTable();
        table.clear();
        table.rows.add(tableData).draw(false);
    } else { // instantiate it for the first time:
        $('#imageListTable').DataTable(
            {
                data: tableData,
                processing: true,
                bFilter: false, // text search
                bLengthChange: false,
                bSort: false,
                stateSave: false,
                select: false,
                paging: true,
                responsive: true,
                "aoColumns": [
                    { "sTitle": "" },
                    { "sTitle": "" },
                    { "sTitle": "" },
                    { "sTitle": "" },
                    { "sTitle": "" }
                ],
                "fnInitComplete": function (oSettings) {
                    $('.dataTables_scrollHead thead').hide();
                }
            },
        );
    }
}

function scaleOnChange(input) {
    p = parseFloat(input.value);
    if (isNaN(p)) p = 0.396127;
    else if (p < 0.015) p = 0.015;
    else if (p > 60) p = 60;

    document.getElementById('scale').value = p;
    loadImageList();
}

function optOnChange(input) {
    var v = input.value.toUpperCase();

    var p = ["G", "L", "P", "S", "O", "B", "F", "M", "Q", "I", "A", "X"];
    var f = ["Grid", "Label", "PhotoObjs", "SpecObjs", "Outline",
        "BoundingBox", "Fields", "Masks", "Plates", "InvertImage", "APOGEE", "2MASS Images"];

    var o = "";
    for (var i = 0; i < p.length; i++) {
        var state = v.indexOf(p[i]) > -1;
        if (state) o += p[i];
        if (document.getElementById(f[i]) !== null) {
            document.getElementById(f[i]).checked = state;
        }
    }

    document.getElementById('opt').value = o;
    loadImageList();
}

function setOptInput(t, c) {
    var o = document.getElementById('opt').value;
    if (o.indexOf('X') !== -1 && (c === 'O' || c === 'B' || c === 'F' || c === 'M' || c === 'Q')) {

    } else {
        var r = new RegExp(c);
        if (t.checked && o.indexOf(c) === -1) o += c;
        if (!t.checked) {
            var n = o.indexOf(c);
            if (n > -1) o = o.substring(0, n) + o.substring(n + 1);
        }
        document.getElementById('opt').value = o;
    }
    loadImageList();
}

//----------------------------------
// adjust the zoom value up or down
//----------------------------------
function stepZoomScale(factor) {
    var p = parseFloat(document.getElementById("scale").value);
    if (isNaN(p)) p = 0.396127;
    p *= factor;
    setZoombarScale(p);
}
//----------------------------------
// set the zoom value
//----------------------------------
function setZoomScale(zm) {
    setZoombarScale(0.396127 / Math.pow(2, zm));
}

//----------------------------------
// set the scale value and the zoombar image
//----------------------------------
function setZoombarScale(p) {
    if (p < 0.015) p = 0.015;
    if (p > 60) p = 60;
    document.getElementById('scale').value = p;
    loadImageList();
}
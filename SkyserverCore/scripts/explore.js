function showChart(ra, dec) {
    var url = "../VisualTools/chartinfo?ra=" + ra + "&dec=" + dec;
    var w = window.open(url, "_top");
    w.focus();
}

function showNavi(ra, dec, scale) {
    var url = "../VisualTools/navi?ra=" + ra + "&dec=" + dec + "&scale=" + scale;
    var w = window.open(url, "_blank");
    w.focus();
}

function showNaviFromExplore(ra, dec, scale) {
    var url = "../../VisualTools/navi?ra=" + ra + "&dec=" + dec + "&scale=" + scale;
    var w = window.open(url, "_blank");
    w.focus();
}

function showLink(thelink) {
    document.getElementById(thelink).style.display = "inline";
}
function hideLink(thelink) {
    document.getElementById(thelink).style.display = "none";
}

function showSection(thediv) {
    document.getElementById(thediv).className += " show-section ";
    document.getElementById(thediv).className = document.getElementById(thediv).className.replace(/(?:^|\s)hide-section(?!\S)/g, '');
}

function hideSection(thediv) {
    document.getElementById(thediv).className += "hide-section ";
    document.getElementById(thediv).className = document.getElementById(thediv).className.replace(/(?:^|\s)show-section(?!\S)/g, '');
}

function morePrecise(short, long) {
    var theShortOne = document.getElementById(short);
    var theLongOne = document.getElementById(long);
    theShortOne.style.display = 'none';
    theLongOne.style.display = 'block';
}

function lessPrecise(short, long) {
    var theShortOne = document.getElementById(short);
    var theLongOne = document.getElementById(long);
    theShortOne.style.display = 'block';
    theLongOne.style.display = 'none';
}

function findOtherNames(thera, thedec) {
    var theothernames = document.getElementById("othernames");
    //var sdssnamedisplay = document.getElementById("sdssname");
    $.ajax({
        type: "GET",
        url: "/en/tools/Resolver.ashx?ra=" + thera + "&dec=" + thedec,
        //url: "../Resolver.ashx?ra=" + thera + "&dec=" + thedec,
        success: function (response) {
            if (response.indexOf("Error:") == 0) {
                //alert(response);
                theothernames.innerHTML = "No common name found";
            }
            else {
                var s = response.split('\n');
                theothernames.innerHTML = s[0].substring(6);
                // sdssnamedisplay.innerHTML = <%= Functions.SDSSname(0.0, 0.0)%>;
            }
        },
        error: function (e) {
            alert("Error: Could not resolve coordinates.");
        }
    });
}

function findCommonName(lookUpURL, successAction) {
    console.log(lookUpURL);
    $.ajax({
        type: "GET",
        url: lookUpURL,
        success: function (response) {
            if (response.indexOf("Error:") == 0) {
                return "No common name found";
            }
            else {
                let s = response.split(',');
                //console.log(response + s[0]);

                //let coordinationName = s.find(x => x.startsWith('NAME'));
                var coordinationName = (s[0] == '1') ? s[1] : "Common name not found";
                if ( coordinationName.startsWith("NAME ") ) coordinationName.substring(5)
                successAction(coordinationName);
            }
        },
        error: function (e) {
            alert("Error: There is a connection problem.");
        }
    });
}

function updateCommonName(newData) {
    var theothernames = document.getElementById("othernames");
    theothernames.innerHTML = newData;
}

function saveBook() {
    $.ajax({
        url: SAVETONOTEBOOKLINK,
        success: function success(response, status, xhr) {
            $("#add-object-to-notes").fadeTo(2500, 500).slideUp(500, function () {
                $("#add-object-to-notes").slideUp(500);
            });
        },
        error: function error(XMLHttpRequest, textStatus, errorThrown) {
            alert("Unable to add object to notes.");
        }
    });
}

// KNOWN BROKEN LINKS
// Add "comingsoon" and "broken_link" class to known broken Domain Names.
(function ($) {
    $(document).ready(function () {
        var $dns = ["https://dr13.sdss.org/infrared", "https://dr13.sdss.org/optical", "http://dr13.sdss.org/infrared", "http://dr13.sdss.org/optical"];
        var $dns = [];//no links to be modified
        $dns.forEach(function (elem, indx, arr) {
            $('a[href^="' + elem + '"]').addClass("broken_link");
            $('a[href^="' + elem + '"]').addClass("comingsoon");
        });
    });
})(jQuery);
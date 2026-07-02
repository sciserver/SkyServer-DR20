// =============================================================================
// based on https://github.com/Leaflet/Leaflet/issues/3575#issuecomment-150544739

if (window?.chrome !== undefined) {
    const originalInitTile = L.GridLayer.prototype._initTile;

    L.GridLayer.include({
        _initTile: function (tile) {
            originalInitTile.call(this, tile);

            const tileSize = this.getTileSize();

            tile.style.width = `${tileSize.x + 1}px`;
            tile.style.height = `${tileSize.y + 1}px`;
        }
    });
}

// =============================================================================

function getScale(base_scale, zoom) {
    return base_scale / Math.pow(2, zoom);
}

function getDecCoef(dec){
    return 1 / Math.cos(dec * Math.PI / 180);
}

function haversine_d(ra1, dec1, ra2, dec2) {
    const degToRad = Math.PI / 180;
    ra1 = ra1 * degToRad;
    dec1 = dec1 * degToRad;
    ra2 = ra2 * degToRad;
    dec2 = dec2 * degToRad;

    const term1 = Math.pow(Math.sin((dec1 - dec2) / 2), 2);
    const term2 = Math.cos(dec1) * Math.cos(dec2) * Math.pow(Math.sin((ra1 - ra2) / 2), 2);

    return 2 * Math.asin(Math.sqrt(term1 + term2)) / degToRad;
}

// based on showCanvas.js xy2RaDec
function xyToRaDec(latlng, referenceRA, referenceDec, scale) {
    const degToRad = Math.PI / 180;
    const referenceRA_rad = referenceRA * degToRad;
    const referenceDec_rad = referenceDec * degToRad;

    const thetaPhi = xyToThetaPhi(latlng, scale);
    const prevPhi = 180 * degToRad;

    const st = Math.sin(thetaPhi.theta);
    const ct = Math.cos(thetaPhi.theta);
    const cdp = Math.cos(referenceDec_rad);
    const sdp = Math.sin(referenceDec_rad);

    const ra = referenceRA_rad + Math.atan2(-ct * Math.sin(thetaPhi.phi - prevPhi), st * cdp - ct * sdp * Math.cos(thetaPhi.phi - prevPhi));
    const dec = Math.asin(st * sdp + ct * cdp * Math.cos(thetaPhi.phi - prevPhi));

    return {ra: ra / degToRad, dec: dec / degToRad};
}

// based on showCanvas.js xy2ThetaPhi
function xyToThetaPhi(latlng, scale) {
    const x = -scale * latlng.lng;
    const y = -scale * latlng.lat;
    const r = Math.sqrt(x*x + y*y);
    let theta = 0;
    if (r !== 0) {
        theta = Math.atan(180 / (Math.PI * r));
    } else {
        theta = Math.PI / 2;
    }
    const phi = Math.atan2(x, -y);
    return {theta: theta, phi: phi};
}


// =============================================================================
// Grid and scale bar
//  grid
L.Control.DisplayGrid = L.Control.extend({
    onAdd: function (map) {
        const div = L.SVG.create("svg");
        div.id = 'displayGrid';
        // div.style.width = 100 + '%';
        // div.style.height = 100 + '%';
        div.viewBox = `0 0 100 100`;
        div.innerHTML = `
            <line class="grid" x1="10%" y1="50%" x2="40%" y2="50%" />
            <line class="grid" x1="60%" y1="50%" x2="90%" y2="50%" />
            <line class="grid" x1="50%" y1="90%" x2="50%" y2="60%" />
            <line class="grid" x1="50%" y1="40%" x2="50%" y2="10%" />
        `;
        return div
    },
    onRemove: function (map) {
    },
});

L.control.displayGrid = function (opts) {
    return new L.Control.DisplayGrid(opts);
}

// scale bar
L.Control.NaviScaleBar = L.Control.Scale.extend({
    options : {
        minPixelScale : 0.3961267,
        nDecimals : 1,
    },

    _updateMetric: function (maxPixels) {
        const pixels = this._getRoundNum(maxPixels);

        const raDec = this._map.getCenterRaDec();

        //let distance = getDecCoef(raDec.dec) * pixels * this.options.minPixelScale;
        let distance = pixels * this.options.minPixelScale;

        let units;
        if (distance > 60) {
            distance = distance / 60;
            units = "'";
        }
        else {
            units = '"';
        }

        const label = distance.toFixed(this.options.nDecimals) + units;

        this._updateScale(this._mScale, label, pixels / maxPixels);
    }
});

L.control.naviScaleBar = function (opts) {
    return new L.Control.NaviScaleBar(opts);
}
// =============================================================================

// =============================================================================
// Constrol that displays the label text
L.Control.Label = L.Control.extend({
    options : {
        displayHTML : '',
        nativeScale : 0.3961267,
        nDecimals: 5,
        minPixelScale: -1000
    },

    makeText: function (ra, dec, scale) {
        const zoomRatio = this.options.nativeScale / scale;

        let left = 1;
        let right = 1;
        const format = (i) => { return i % 1 == 0 ? Math.round(i) : i.toFixed(1) };

        if (zoomRatio < 1) {
            left = 1;
            right = 1 / zoomRatio;
        } else if (zoomRatio > 1) {
            left = zoomRatio;
            right = 1;
        }

        const labelText = `
            <p class="label">SDSS ${RELEASE}</p>
            <p class="label">RA: ${ra.toFixed(this.options.nDecimals)} Dec: ${dec.toFixed(this.options.nDecimals)}</p>
            <p class="label">Scale: ${scale} arcsec/pix</p>
            <p class="label">Zoom: ${format(left)}:${format(right)}</p>
        `;

        return labelText;
    },


    onAdd: function (map) {
        const raDec = map.getCenterRaDec();
        const scale = map.getScale();

        const div = L.DomUtil.create('div', 'label');
        div.innerHTML = this.makeText(raDec.ra, raDec.dec, scale);
        this.options.displayHTML = div;

        return div;
    },

    update: function (map) {

        // const scale = getScale(map.options.scale, map.getZoom());
        // const xy = map.project(map.getCenter(), map.getZoom());
        // const latlng = {lat: xy.y, lng: xy.x};
        // const raDec = xyToRaDec(
        //     latlng,
        //     map.options.referenceRA,
        //     map.options.referenceDec,
        //     scale
        // );
        const raDec = map.getCenterRaDec();
        const scale = map.getScale();
        this.options.displayHTML.innerHTML = this.makeText(raDec.ra, raDec.dec, scale);
    },

    onRemove: function (map) {
    },
});

L.control.label = function (opts) {
    return new L.Control.Label(opts);
}
// =============================================================================

// =============================================================================
// Custom map class that keeps track of the intial RA/Dec/Scale that the map
// was initialized with
L.NaviMap = L.Map.extend({
    options: {
        maxPixelScale: 0.79,
        referenceRA: 0,
        referenceDec: 0,
    },

    initialize: function (id, options) {
        L.setOptions(this, options);
        L.Map.prototype.initialize.call(this, id, options);
    },

    getCenterRaDec: function () {
        return this.getRaDec(this.getCenter());
    },

    getRaDec: function (inputLatlng) {
        const xy = this.project(inputLatlng, this.getZoom());
        const latlng = {lat: xy.y, lng: xy.x};
        const scale = getScale(this.options.maxPixelScale, this.getZoom());
        const raDec = xyToRaDec(
            latlng,
            this.options.referenceRA,
            this.options.referenceDec,
            scale / 3600
        );
        return raDec;
    },

    getScale: function () {
        return getScale(this.options.maxPixelScale, this.getZoom());
    },
});

L.naviMap = function (id, options) {
    return new L.NaviMap(id, options);
};
// =============================================================================


// =============================================================================
// Custom tile layer class that keeps track of the intial RA/Dec/Scale that the
// map was initialized with
L.TileLayer.Navi = L.TileLayer.extend({

    options: {
        referenceRA: 0,
        referenceDec: 0,
        initialScale: 0.79, // arcseconds per pixel
        urlOptions: "",
        queryRadius: 256,
        imageJpegURL: "http://test.preprod.skyserver.sdss.org/DR17/SkyserverWS/ImgCutout/getJpeg",

    },

    initialize: function (options) {
        L.setOptions(this, options);
    },

    getTileUrl: function (coords) {
        // coords is an object with x, y, and z properties

        const ra = this.options.referenceRA;
        const dec = this.options.referenceDec;
        const pixelScale = this.options.initialScale / Math.pow(2, coords.z);

        const offsetY = 256 * coords.y;
        const offsetX = 256 * coords.x;

        return this.options.imageJpegURL
               + `?ra=${ra}&dec=${dec}`
               + `&scale=${pixelScale}&width=256&height=256`
               + `&offset_x=${offsetX+128}&offset_y=${offsetY+128}`
               + `&radius=${this.options.queryRadius}`
               + `&opt=${this.options.urlOptions}`;

    }
});

L.tileLayer.navi = function (opts) {
    return new L.TileLayer.Navi(opts);
}
// =============================================================================


// =============================================================================
// Custom tile layer that diaplays the tile grid with some debug information
L.GridLayer.DebugCoords = L.GridLayer.extend({

    options: {
        referenceRA: 0,
        referenceDec: 0,
        initialScale: 0.79, // arcseconds per pixel
    },

    initialize: function (options) {
        L.setOptions(this, options);
    },

    createTile: function (coords) {
        // coords is an object with x, y, and z properties


        const ra = this.options.referenceRA;
        const dec = this.options.referenceDec;
        const pixelScale = this.options.initialScale / Math.pow(2, coords.z);

        const offsetY = 256 * coords.y;
        const offsetX = 256 * coords.x;

        var tile = document.createElement('div');
        tile.innerHTML = [coords.x, coords.y, coords.z, ra, dec].join(', ');
        tile.innerHTML = `
            z: ${coords.z} y: ${coords.y} x: ${coords.x}<br>
            reference ra: ${ra}<br>
            reference dec: ${dec}<br>
            cos: ${getDecCoef(dec)}<br>
            scale: ${pixelScale}<br>
        `
        tile.style.outline = '1px solid red';
        tile.style.webkitTextFillColor = 'red';
        return tile;
    }
});

L.gridLayer.debugCoords = function(opts) {
    return new L.GridLayer.DebugCoords(opts);
};
// =============================================================================













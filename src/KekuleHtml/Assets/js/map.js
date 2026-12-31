// "save page as -> complete" in chrome/firefox stores the current dom, i.e. the finished map with everything
// leaflet put into and onto the container. this script then runs again in the saved copy and would build a
// second map on top. so always start from the container exactly as written above.
document.getElementById('migrationMap').outerHTML = '<div id="migrationMap"></div>';

// everything the map shows comes from the report as json, see the element with this id. a saved copy of the page keeps it.
const migrationData = JSON.parse(document.getElementById('migrationData').textContent);

const migrationMap = L.map('migrationMap');

migrationMap.addControl(new L.Control.FullScreen());

// kept, as printing waits for its tiles
const migrationTiles = L.tileLayer(
    'https://tile.openstreetmap.de/{z}/{x}/{y}.png',
    {
        maxZoom: 18,
        // the link names the licence of the map data. a new tab keeps the report open.
        attribution: '©️ <a href="https://www.openstreetmap.org/copyright" target="_blank" rel="noopener">OpenStreetMap</a>',
    })
    .addTo(migrationMap);

// one layer per family branch, keyed by its colour name, so a whole branch can be shown or hidden at once
const migrationLayers = {};

// the circles of the map in the order they were added: the biggest first, so smaller ones of any colour lie on top of them
let migrationMarkers = [];

function createMigrationMarker(cluster)
{
    // leaflet rewrites string popup contents on every update(), which would collapse the details again.
    // on the other hand an element is only detached and re-attached, so the open state survives.
    const content = document.createElement('div');
    // the names in it arrive escaped for html, see HtmlWriter
    content.innerHTML = cluster.popup;

    const details = content.querySelector('details');

    const marker = L.circleMarker(
        [cluster.latitude, cluster.longitude],
        {
            radius: cluster.radius,
            color: cluster.hex,
            fillColor: cluster.hex,
            fillOpacity: cluster.opacity,
            weight: 1
        })
        .bindPopup(content, {minWidth: 240, maxWidth: 800})
        // beside the circle instead of on top of it, on either side
        .bindTooltip(cluster.tooltip, {offset: [cluster.radius, 0], opacity: 1});

    // leaflet opens the tooltip on a click as well. the popup starts with the same line, so the tooltip stays away while it is open.
    marker.on('tooltipopen', function()
    {
        if (marker.isPopupOpen())
            marker.closeTooltip();
    });

    // leaflet listens for the focus of a circle with a tooltip, which lets the browser focus it on a click. that would draw a
    // frame around the circle and take the keys from the map, like the arrows or escape to close the popup.
    marker.on('mousedown', function(e) { e.originalEvent.preventDefault(); });

    // the popup gets wider when the details are opened. re-run leaflet's layout so the tip stays on the
    // circle and the grown popup is panned back into view.
    details.addEventListener('toggle', function()
    {
        const focused = document.activeElement;

        marker.getPopup().update();

        // update() re-attaches the content node, which drops keyboard focus from the summary.
        if (focused && content.contains(focused))
        {
            focused.focus({preventScroll: true});
        }
    });

    // the details can also be closed by clicking any of its content, but not by clicking the summary,
    // which toggles on its own.
    details.addEventListener('click', function(e)
    {
        if (!e.target.closest('summary'))
        {
            details.open = false;
        }
    });

    // always start collapsed the next time this popup is opened.
    marker.on('popupclose', function() { details.open = false; });

    // the branch whose layer the circle belongs to
    marker.branch = cluster.colour;

    return marker;
}

// the layers in the order of the legend, each listed in the layer control with the legend's dot and surname
const migrationOverlays = {};

migrationData.branches.forEach(function(branch)
{
    migrationLayers[branch.colour] = L.layerGroup().addTo(migrationMap);

    // leaflet inserts the label as html, so it arrives escaped for html
    migrationOverlays[branch.label] = migrationLayers[branch.colour];
});

// the births only are a second set of circles, drawn by the report like a map of their own. an empty layer stands for the
// choice between the two sets: it is the last entry of the layer control and so follows the map just like the branches.
const birthLayer = L.layerGroup();
const hasBirthplaces = migrationData.birthClusters.length > 0;

if (hasBirthplaces)
    migrationOverlays[migrationData.birthLabel] = birthLayer;

const migrationLayersControl = L.control.layers(null, migrationOverlays).addTo(migrationMap);

// the icon of the collapsed control is a link without text, so its title is the name screen readers announce. leaflet's
// own is english only and cannot be set via an option. as a tooltip it never shows: hover and focus expand the control at once.
const migrationLayersToggle = migrationLayersControl.getContainer().querySelector('.leaflet-control-layers-toggle');
migrationLayersToggle.title = migrationData.toggleTitle;

// leaflet's icon is an image file which a saved copy of the page lacks, see report.css. the report brings its own.
migrationLayersToggle.innerHTML = migrationData.toggleIcon;

// the data comes with the biggest circles first, see migrationMarkers
const allMarkers = migrationData.clusters.map(createMigrationMarker);
const birthMarkers = migrationData.birthClusters.map(createMigrationMarker);

// puts the circles of one of the two sets onto the layers of the branches. which branches are shown stays as it is.
function showMigrationMarkers(markers)
{
    Object.values(migrationLayers).forEach(function(layer) { layer.clearLayers(); });

    migrationMarkers = markers;
    markers.forEach(function(marker) { marker.addTo(migrationLayers[marker.branch]); });
}

showMigrationMarkers(allMarkers);

// the view is fitted to the circles shown at first, switching to the births only keeps it
if (allMarkers.length > 0)
{
    migrationMap.fitBounds(
        allMarkers.map(function(marker) { return marker.getLatLng(); }),
        {
            padding: [40, 40]
        });
}

// the legend switches the branches and the births only as well. the map is the only place that knows what is shown: the legend
// switches the layers there, and the layer control as well as the legend follow every change. the view stays where it is.
const migrationLegendButtons = document.querySelectorAll('.migrationLegend button[data-colour]');

function updateMigrationLegend()
{
    migrationLegendButtons.forEach(function(button)
    {
        button.setAttribute('aria-pressed', migrationMap.hasLayer(migrationLayers[button.dataset.colour]));
    });

    if (!hasBirthplaces)
        return;

    // the switch of the map and the one of the research focus show the same choice
    document.querySelectorAll('.birthSwitch input').forEach(function(input) { input.checked = migrationMap.hasLayer(birthLayer); });

    // leaflet builds the entries of its control anew when a layer changes, so its checkbox is named a switch each time
    migrationLayersControl.getContainer().querySelector('.birthEntry').closest('label').querySelector('input').setAttribute('role', 'switch');
}

if (hasBirthplaces)
{
    // listens on the document, as the research focus comes later in the page and its switch is not there yet
    document.addEventListener('change', function(e)
    {
        if (!e.target.closest('.birthSwitch'))
            return;

        if (e.target.checked)
            migrationMap.addLayer(birthLayer);
        else
            migrationMap.removeLayer(birthLayer);
    });
}

migrationLegendButtons.forEach(function(button)
{
    button.addEventListener('click', function()
    {
        const layer = migrationLayers[button.dataset.colour];

        if (migrationMap.hasLayer(layer))
            migrationMap.removeLayer(layer);
        else
            migrationMap.addLayer(layer);
    });
});

migrationMap.on('overlayadd overlayremove', function(e)
{
    if (e.layer === birthLayer)
        showMigrationMarkers(migrationMap.hasLayer(birthLayer) ? birthMarkers : allMarkers);

    updateMigrationLegend();
});

// leaflet draws a branch as a whole: the first time once the map has its view (see fitBounds above) and again whenever it is
// shown again, then on top of all others. so its big circles would cover the small ones of the other branches.
// bring every circle on the map to the front once more in the original order, so the smallest end up on top again.
function sortMigrationMarkers()
{
    migrationMarkers.forEach(function(marker)
    {
        if (migrationMap.hasLayer(marker))
            marker.bringToFront();
    });
}

sortMigrationMarkers();

migrationMap.on('overlayadd', sortMigrationMarkers);

// "save page as -> complete" stores the legend as it was switched, but the map starts with all branches again
updateMigrationLegend();

// printing the map on its own: the area visible on screen is fitted onto a landscape page (see #migration.mapPrint).
// the area is kept rather than the zoom: the zoom follows the size of the paper, in or out. fitBounds never cuts off any of
// the visible area, so where the paper's aspect ratio differs from the screen's, the printout shows a little more around it.
sectionPrintHooks.migration =
{
    view: null,

    prepare: function(done)
    {
        const visible = migrationMap.getBounds();

        this.view =
        {
            center: migrationMap.getCenter(),
            zoom: migrationMap.getZoom(),
            zoomSnap: migrationMap.options.zoomSnap
        };

        document.getElementById('migration').classList.add('mapPrint');

        // quarter zoom steps let the area fill the paper more closely than whole steps would
        migrationMap.options.zoomSnap = 0.25;
        migrationMap.invalidateSize({ animate: false, pan: false });
        migrationMap.fitBounds(visible, { animate: false });

        whenMigrationTilesLoaded(done);
    },

    restore: function()
    {
        document.getElementById('migration').classList.remove('mapPrint');

        migrationMap.options.zoomSnap = this.view.zoomSnap;
        migrationMap.invalidateSize({ animate: false, pan: false });
        migrationMap.setView(this.view.center, this.view.zoom, { animate: false });
    }
};

// the print dialog takes its picture right away, so the tiles of the new area have to be there first.
// without a network they never arrive, hence the time limit: then the map is printed as far as it got.
function whenMigrationTilesLoaded(done)
{
    let finished = false;

    function finish()
    {
        if (finished)
            return;

        finished = true;

        clearTimeout(timeout);
        migrationTiles.off('load', finish);

        // loaded tiles still fade in (0.2s)
        setTimeout(done, 300);
    }

    const timeout = setTimeout(finish, 3000);

    migrationTiles.on('load', finish);

    // all tiles of the new area may already be cached, then no load event follows
    if (!migrationTiles.isLoading())
        finish();
}

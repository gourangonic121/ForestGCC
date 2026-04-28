const mapElement = document.getElementById("wokha-map");

if (mapElement && window.L) {
    const reports = JSON.parse(mapElement.dataset.reports || "[]");
    const map = L.map(mapElement, {
        zoomControl: true,
        scrollWheelZoom: true
    }).setView([26.0982, 94.2584], 10);

    L.tileLayer("https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png", {
        maxZoom: 18,
        attribution: "&copy; OpenStreetMap contributors"
    }).addTo(map);

    const severityColors = {
        Low: "#24513b",
        Medium: "#d68118",
        High: "#b33131",
        Critical: "#7b1010"
    };

    const bounds = [];

    reports.forEach((report) => {
        const color = severityColors[report.Severity] || "#137c75";
        const marker = L.circleMarker([report.Latitude, report.Longitude], {
            radius: Math.max(8, Math.min(18, 7 + report.ElephantCount)),
            color,
            weight: 2,
            fillColor: color,
            fillOpacity: 0.72
        }).addTo(map);

        marker.bindPopup(`
            <strong>${escapeHtml(report.LocationName)}</strong>
            ${escapeHtml(report.IncidentType)} · ${escapeHtml(report.Severity)}<br>
            Elephants: ${report.ElephantCount}<br>
            Status: ${escapeHtml(report.Status)}<br>
            ${escapeHtml(report.ReportedAt)}
        `);

        bounds.push([report.Latitude, report.Longitude]);
    });

    if (bounds.length > 1) {
        map.fitBounds(bounds, { padding: [36, 36] });
    }
}

function escapeHtml(value) {
    return String(value ?? "")
        .replaceAll("&", "&amp;")
        .replaceAll("<", "&lt;")
        .replaceAll(">", "&gt;")
        .replaceAll('"', "&quot;")
        .replaceAll("'", "&#039;");
}

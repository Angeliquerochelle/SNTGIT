window.leafletPicker = {
    maps: {},

    // Bounding box around the Cotabato / SOCCSKSARGEN area, used to bias
    // (not restrict) search results toward places near Midsayap.
    // format: left(lon),top(lat),right(lon),bottom(lat)
    _regionViewbox: '124.0,8.2,125.6,6.4',

    // Center point used for Photon's location-bias params.
    _regionCenterLat: 7.198683,
    _regionCenterLng: 124.535686,

    _createBaseLayers: function () {
        const osm = L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
            attribution: '&copy; OpenStreetMap contributors',
            maxZoom: 19
        });

        const satellite = L.tileLayer('https://server.arcgisonline.com/ArcGIS/rest/services/World_Imagery/MapServer/tile/{z}/{y}/{x}', {
            attribution: 'Tiles &copy; Esri &mdash; Source: Esri, Maxar, Earthstar Geographics, and the GIS User Community',
            maxZoom: 19
        });

        const baseLayers = {
            "Street Map": osm,
            "Satellite": satellite
        };

        return { osm, satellite, baseLayers };
    },

    init: function (elementId, lat, lng, dotnetRef) {
        this.destroy(elementId);

        const startLat = (lat && lat !== 0) ? lat : 7.198683;
        const startLng = (lng && lng !== 0) ? lng : 124.535686;

        const map = L.map(elementId).setView([startLat, startLng], 16);

        const { osm, baseLayers } = this._createBaseLayers();
        osm.addTo(map);
        L.control.layers(baseLayers, null, { position: 'topright', collapsed: true }).addTo(map);

        const marker = L.marker([startLat, startLng], { draggable: true }).addTo(map);

        marker.on('dragend', function (e) {
            const pos = e.target.getLatLng();
            dotnetRef.invokeMethodAsync('OnCoordinatesChanged', pos.lat, pos.lng);
        });

        map.on('click', function (e) {
            marker.setLatLng(e.latlng);
            dotnetRef.invokeMethodAsync('OnCoordinatesChanged', e.latlng.lat, e.latlng.lng);
        });

        this.maps[elementId] = { map: map, marker: marker, circle: null, dotnetRef: dotnetRef };

        setTimeout(function () { map.invalidateSize(); }, 200);
    },

    initReadOnly: function (elementId, lat, lng, radiusMeters) {
        this.destroy(elementId);

        const map = L.map(elementId, { scrollWheelZoom: true }).setView([lat, lng], 17);

        const { osm, baseLayers } = this._createBaseLayers();
        osm.addTo(map);
        L.control.layers(baseLayers, null, { position: 'topright', collapsed: true }).addTo(map);

        const marker = L.marker([lat, lng]).addTo(map)
            .bindPopup('OJT Site Location');

        const circle = L.circle([lat, lng], {
            radius: radiusMeters > 0 ? radiusMeters : 50,
            color: '#1a2347',
            fillColor: '#2d3d8f',
            fillOpacity: 0.15,
            weight: 2
        }).addTo(map);

        this.maps[elementId] = { map: map, marker: marker, circle: circle };

        setTimeout(function () { map.invalidateSize(); }, 200);
    },

    initMultiMarker: function (elementId, companies) {
        this.destroy(elementId);

        const map = L.map(elementId, { scrollWheelZoom: true }).setView([7.198683, 124.535686], 13);

        const { osm, baseLayers } = this._createBaseLayers();
        osm.addTo(map);
        L.control.layers(baseLayers, null, { position: 'topright', collapsed: true }).addTo(map);

        const markers = [];
        const bounds = [];

        companies.forEach(function (c) {
            if (!c.latitude || !c.longitude || (c.latitude === 0 && c.longitude === 0)) return;

            const marker = L.marker([c.latitude, c.longitude]).addTo(map);

            const statusBadge = c.isActive
                ? '<span style="background:#198754;color:#fff;padding:2px 8px;border-radius:10px;font-size:11px;">Active</span>'
                : '<span style="background:#6c757d;color:#fff;padding:2px 8px;border-radius:10px;font-size:11px;">Inactive</span>';

            const popupHtml = `
                <div style="min-width:200px;">
                    <div style="font-weight:600;font-size:14px;margin-bottom:4px;">${c.companyName}</div>
                    <div style="margin-bottom:6px;">${statusBadge}</div>
                    <div style="font-size:12px;color:#555;margin-bottom:2px;">${c.address || 'No address on file'}</div>
                    <div style="font-size:12px;color:#555;margin-bottom:2px;">Contact: ${c.contactPerson || '—'}</div>
                    <div style="font-size:12px;color:#555;margin-bottom:6px;">${c.contactNo || '—'}</div>
                    <a href="/admin/users/companies/${c.id}" style="font-size:12px;font-weight:600;color:#2d3d8f;">View / Edit &rarr;</a>
                </div>
            `;

            marker.bindPopup(popupHtml);
            markers.push(marker);
            bounds.push([c.latitude, c.longitude]);
        });

        if (bounds.length > 0) {
            map.fitBounds(bounds, { padding: [40, 40], maxZoom: 16 });
        }

        this.maps[elementId] = { map: map, markers: markers };

        setTimeout(function () { map.invalidateSize(); }, 200);
    },

    updateMarker: function (elementId, lat, lng) {
        const entry = this.maps[elementId];
        if (entry && entry.marker && entry.map) {
            entry.marker.setLatLng([lat, lng]);
            entry.map.setView([lat, lng], entry.map.getZoom());
            if (entry.circle) entry.circle.setLatLng([lat, lng]);
        }
    },

    // ── Internal: query Nominatim ───────────────────────────────────────
    _searchNominatim: async function (query) {
        try {
            const url = `https://nominatim.openstreetmap.org/search?format=json` +
                `&q=${encodeURIComponent(query)}` +
                `&limit=6&countrycodes=ph&addressdetails=1` +
                `&viewbox=${this._regionViewbox}&bounded=0`;

            const response = await fetch(url, { headers: { 'Accept-Language': 'en' } });
            if (!response.ok) return [];
            const results = await response.json();
            if (!results || results.length === 0) return [];

            return results.map(r => ({
                lat: parseFloat(r.lat),
                lng: parseFloat(r.lon),
                displayName: r.display_name,
                source: 'nominatim'
            }));
        } catch (err) {
            console.error('Nominatim search error:', err);
            return [];
        }
    },

    // ── Internal: query Photon (Komoot) — different OSM indexing/fuzzy
    // matching than Nominatim, sometimes finds POIs Nominatim misses. ──
    _searchPhoton: async function (query) {
        try {
            const url = `https://photon.komoot.io/api/?q=${encodeURIComponent(query)}` +
                `&limit=6&lang=en` +
                `&lat=${this._regionCenterLat}&lon=${this._regionCenterLng}` +
                `&location_bias_scale=0.2`;

            const response = await fetch(url);
            if (!response.ok) return [];
            const data = await response.json();
            if (!data || !data.features || data.features.length === 0) return [];

            return data.features
                .filter(f => f.properties && f.properties.country === 'Philippines')
                .map(f => {
                    const p = f.properties;
                    const parts = [p.name, p.street, p.district, p.city, p.state, p.country]
                        .filter(v => v && v.trim().length > 0);
                    return {
                        lat: f.geometry.coordinates[1],
                        lng: f.geometry.coordinates[0],
                        displayName: parts.join(', '),
                        source: 'photon'
                    };
                });
        } catch (err) {
            console.error('Photon search error:', err);
            return [];
        }
    },

    // 🆕 Returns a merged, de-duped LIST of candidate places from Nominatim
    // AND Photon (both free, both OSM-based, but different fuzzy-matching —
    // running both catches more POIs than either alone).
    searchSuggestions: async function (query) {
        if (!query || query.trim().length < 3) return [];
        const q = query.trim();

        const [nominatimResults, photonResults] = await Promise.all([
            this._searchNominatim(q),
            this._searchPhoton(q)
        ]);

        // Nominatim first (usually cleaner addresses), then Photon extras
        const combined = [...nominatimResults, ...photonResults];

        const seen = new Set();
        const list = [];
        for (const r of combined) {
            if (!r.displayName || isNaN(r.lat) || isNaN(r.lng)) continue;
            const key = `${r.lat.toFixed(4)},${r.lng.toFixed(4)}`;
            if (seen.has(key)) continue;
            seen.add(key);
            list.push({ lat: r.lat, lng: r.lng, displayName: r.displayName });
            if (list.length >= 8) break;
        }
        return list;
    },

    // 🆕 Applies a chosen suggestion (user clicked it in the dropdown) to the map
    applySuggestion: function (elementId, lat, lng) {
        const entry = this.maps[elementId];
        if (entry && entry.map) {
            entry.map.setView([lat, lng], 17);
            if (entry.marker) entry.marker.setLatLng([lat, lng]);
            if (entry.circle) entry.circle.setLatLng([lat, lng]);
            if (entry.dotnetRef) {
                entry.dotnetRef.invokeMethodAsync('OnCoordinatesChanged', lat, lng);
            }
        }
    },

    // Kept for backward compatibility (Enter key / Search button = use the top match)
    search: async function (elementId, query) {
        const list = await this.searchSuggestions(query);
        if (list.length === 0) return null;
        const top = list[0];
        this.applySuggestion(elementId, top.lat, top.lng);
        return top;
    },

    destroy: function (elementId) {
        const entry = this.maps[elementId];
        if (entry && entry.map) {
            entry.map.remove();
        }
        delete this.maps[elementId];
    }
};
window.geolocationHelper = {
    getCurrentPosition: function () {
        return new Promise((resolve) => {
            if (!navigator.geolocation) {
                resolve({ success: false, error: "Geolocation is not supported by this browser." });
                return;
            }
            navigator.geolocation.getCurrentPosition(
                (pos) => {
                    resolve({
                        success: true,
                        lat: pos.coords.latitude,
                        lng: pos.coords.longitude,
                        accuracy: pos.coords.accuracy // meters — lower is better/more precise
                    });
                },
                (err) => {
                    let message = "Unable to get your location.";
                    if (err.code === err.PERMISSION_DENIED) message = "Location permission denied. Please enable it in your browser settings.";
                    else if (err.code === err.POSITION_UNAVAILABLE) message = "Location information is unavailable.";
                    else if (err.code === err.TIMEOUT) message = "Location request timed out.";
                    resolve({ success: false, error: message });
                },
                { enableHighAccuracy: true, timeout: 10000, maximumAge: 0 }
            );
        });
    }
};
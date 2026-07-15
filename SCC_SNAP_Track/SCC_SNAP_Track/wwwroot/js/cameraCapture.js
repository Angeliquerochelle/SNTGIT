// Live camera capture for student attendance (Time In / Time Out).
// Deliberately does NOT support file picking — photo must come from a live
// getUserMedia stream so it can't be faked with an old/gallery photo.
window.cameraCapture = {
    streams: {},
    start: async function (videoId) {
        try {
            const stream = await navigator.mediaDevices.getUserMedia({
                video: { facingMode: "user", width: { ideal: 720 }, height: { ideal: 540 } },
                audio: false
            });
            const video = document.getElementById(videoId);
            if (!video) return false;
            video.srcObject = stream;
            await video.play();
            this.streams[videoId] = stream;
            return true;
        } catch (err) {
            console.error("Camera error:", err);
            return false;
        }
    },
    capture: function (videoId, canvasId) {
        const video = document.getElementById(videoId);
        const canvas = document.getElementById(canvasId);
        if (!video || !canvas) return null;

        // Guard: video not ready yet — avoid capturing a blank/black frame
        if (video.readyState < 2 || video.videoWidth === 0 || video.videoHeight === 0) {
            console.error("Video not ready for capture yet.");
            return null;
        }

        // Cap max dimension at 720px to keep the base64 payload small
        // enough for SignalR without relying solely on the raised message-size limit.
        const maxDim = 720;
        let w = video.videoWidth;
        let h = video.videoHeight;
        if (w > maxDim || h > maxDim) {
            const scale = maxDim / Math.max(w, h);
            w = Math.round(w * scale);
            h = Math.round(h * scale);
        }

        canvas.width = w;
        canvas.height = h;
        const ctx = canvas.getContext("2d");
        ctx.drawImage(video, 0, 0, w, h);
        const dataUrl = canvas.toDataURL("image/jpeg", 0.8);
        this.stop(videoId);
        return dataUrl;
    },
    stop: function (videoId) {
        const stream = this.streams[videoId];
        if (stream) {
            stream.getTracks().forEach(t => t.stop());
            delete this.streams[videoId];
        }
        const video = document.getElementById(videoId);
        if (video) video.srcObject = null;
    }
};
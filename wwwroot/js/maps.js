// /wwwroot/js/maps.js
(() => {
    let resolveReady;
    const ready = new Promise(res => (resolveReady = res));

    // Define the callback BEFORE loading the Google script.
    window.initMap = () => {
        console.debug("[maps] initMap fired");
        resolveReady();
    };

    async function ensureMapsReady() {
        // Wait for the callback the Google script will invoke
        await ready;

        // One extra microtask to ensure google is wired
        if (!window.google || !google.maps) {
            await new Promise(r => setTimeout(r, 0));
        }
        if (!window.google || !google.maps) {
            throw new Error("google.maps not present after initMap");
        }

        const { Map } = await google.maps.importLibrary("maps");
        return { Map };
    }

    window.blazorMaps = {
        create: async (elementId, options) => {
            try {
                const { Map } = await ensureMapsReady();
                const el = document.getElementById(elementId);
                if (!el) return console.error("[maps] missing element", elementId);

                // Ensure the container actually has size
                if (!el.style.height) el.style.height = "70vh";
                if (!el.style.width) el.style.width = "100%";

                const map = new Map(el, {
                    center: options?.center ?? { lat: 41.5868, lng: -93.6250 },
                    zoom: options?.zoom ?? 11,
                    mapId: options?.mapId,
                    disableDefaultUI: !!options?.disableDefaultUI,
                    mapTypeControl: false,
                    streetViewControl: false,
                    zoomControl: true,
                    fullscreenControl: false,
                });

                if (options?.dotNetRef) {
                    map.addListener("click", (e) =>
                        options.dotNetRef.invokeMethodAsync("OnMapClick", {
                            lat: e.latLng.lat(),
                            lng: e.latLng.lng(),
                        })
                    );
                }

                console.debug("[maps] map created");
            } catch (err) {
                console.error("[maps] failed to create map:", err);
            }
        },
    };
})();

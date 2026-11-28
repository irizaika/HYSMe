const HomePage = (() => {
    let services;

    function init(options = {}) {
        services = {
            petService: PetService,
            petModal: PetModal,
            mapService: MapService,
            petRenderer: PetRenderer,
            sightingModal: SightingModal,
            navigationHelper: NavigationHelper,
            isAuthenticated: options.isAuthenticated === true
        };

        PetForm.init({ petService: services.petService, onSaved: loadPetsInView });
        PetModal.init({
            petService: services.petService,
            petForm: PetForm,
            mapService: services.mapService
        });
        PetRenderer.init({ mapService: services.mapService });
        SightingModal.init({
            sightingService: SightingService,
            mapService: services.mapService,
            onSaved: loadPetsInView
        });

        initHomePage();
    }

    function saveLocation(lat, lng, zoom) {
        localStorage.setItem('userLocation', JSON.stringify({ lat, lng, zoom, timestamp: Date.now() }));
    }

    function getSavedLocation() {
        const raw = localStorage.getItem('userLocation');
        if (!raw) return null;

        const parsed = JSON.parse(raw);
        if (Date.now() - parsed.timestamp > 1000 * 60 * 60) return null;

        return parsed;
    }

    function getUserLocation() {
        if (!navigator.geolocation) {
            initMainMap();
            return;
        }

        navigator.geolocation.getCurrentPosition(
            position => {
                const { latitude, longitude } = position.coords;
                saveLocation(latitude, longitude, 13);
                initMainMap(latitude, longitude, 13);
            },
            () => initMainMap(),
            { enableHighAccuracy: false, maximumAge: 60000 }
        );
    }

    function initMainMap(lat = 56.9496, lng = 24.1052, zoom = 13) {
        const existing = services.mapService.getMap('mainMap');

        if (!existing) {
            services.mapService.createMap('mainMap', lat, lng, zoom);
            loadPetsInView();
            services.mapService.onMoveEnd('mainMap', map => {
                loadPetsInView();
                const center = map.getCenter();
                saveLocation(center.lat, center.lng, map.getZoom());
            });
            return;
        }

        services.mapService.setView('mainMap', lat, lng, zoom);
        saveLocation(lat, lng, zoom);
        loadPetsInView();
    }

    async function loadPetsInView() {
        const bounds = services.mapService.getBounds('mainMap');
        if (!bounds) return;

        const pets = await services.petService.getByBounds(bounds);
        if (pets) renderPets(pets);
    }

    function renderPets(pets) {
        services.mapService.renderMarkers('mainMap', pets, services.petRenderer.createPopupHtml);
        services.petRenderer.renderList(pets, pet => {
            services.navigationHelper.goToPetDetails(pet.petId);
        });
    }

    function initHomePage() {
        const saved = getSavedLocation();
        if (saved) {
            initMainMap(saved.lat, saved.lng, saved.zoom);
        } else {
            initMainMap();
            getUserLocation();
        }
    }

    function handleReportClick() {
        if (!services.isAuthenticated) {
            services.navigationHelper.goToLogin();
            return;
        }

        services.petModal.openCreateModal();
    }

    return { init, handleReportClick, loadPetsInView };
})();
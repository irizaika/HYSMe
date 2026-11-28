const PetDetailsPage = (() => {
    let services;

    function init(pet) {
        services = { mapService: MapService, petService: PetService };
        PetForm.init({ petService: services.petService, onSaved: () => window.location.reload() });
        PetModal.init({
            petService: services.petService,
            petForm: PetForm,
            mapService: services.mapService
        });
        SightingModal.init({
            sightingService: SightingService,
            mapService: services.mapService,
            onSaved: () => window.location.reload()
        });

        services.mapService.createMap('detailsMap', pet.Latitude, pet.Longitude, 13, {
            clickable: false,
            showMarker: true
        });
        renderSightings(pet);
    }

    function renderSightings(pet) {
        if (!pet.Sightings?.length) return;

        services.mapService.renderSightings(pet.Sightings, 'detailsMap');
        const points = [
            [pet.Latitude, pet.Longitude],
            ...pet.Sightings.map(sighting => [sighting.Latitude, sighting.Longitude])
        ];
        services.mapService.fitBounds('detailsMap', points, [50, 50]);
    }

    function focusSighting(lat, lng) {
        services.mapService.setView('detailsMap', lat, lng, 16);
    }

    return { init, focusSighting };
})();

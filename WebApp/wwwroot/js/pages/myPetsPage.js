const MyPetsPage = (() => {
    function init() {
        const dataElement = document.getElementById('myPetsPageData');
        const data = dataElement ? JSON.parse(dataElement.textContent) : { pets: [], sightings: [] };

        PetForm.init({
            petService: PetService,
            onSaved: () => window.location.reload()
        });
        PetModal.init({
            petService: PetService,
            petForm: PetForm,
            mapService: MapService
        });

        const pets = data.pets.filter(pet => Number.isFinite(pet.latitude) && Number.isFinite(pet.longitude));
        const sightings = data.sightings.filter(sighting =>
            Number.isFinite(sighting.latitude) && Number.isFinite(sighting.longitude));
        const points = [
            ...pets.map(pet => [pet.latitude, pet.longitude]),
            ...sightings.map(sighting => [sighting.latitude, sighting.longitude])
        ];
        const center = points.length
            ? points.reduce((total, point) => [total[0] + point[0] / points.length, total[1] + point[1] / points.length], [0, 0])
            : [56.9496, 24.1052];

        MapService.createMap('activityMap', center[0], center[1], 6);
        MapService.renderMarkers('activityMap', pets, pet => `<strong>${pet.name}</strong>`);
        MapService.renderSightings(sightings.map(sighting => ({
            Latitude: sighting.latitude,
            Longitude: sighting.longitude,
            DateSeen: sighting.dateSeen,
            Comment: sighting.comment
        })), 'activityMap');
        MapService.fitBounds('activityMap', points, [40, 40]);
    }

    return { init };
})();

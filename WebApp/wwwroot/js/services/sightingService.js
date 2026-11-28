const SightingService = {
    create(formData) {
        return fetch('/Sightings/CreateSighting', {
            method: 'POST',
            body: formData
        });
    }
};

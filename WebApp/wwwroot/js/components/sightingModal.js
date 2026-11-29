const SightingModal = (() => {
    let services;

    function init(deps) {
        services = deps;
        enableValidationAutoClear('createSightingForm');
    }

    function openModal(petId, latitude, longitude) {
        document.getElementById('sightingPetId').value = petId;

        bootstrap.Modal.getOrCreateInstance(
            document.getElementById('createPetSightingModal')
        ).show();

        setTimeout(() => {
            services.mapService.createMap('modalSightingMap', latitude, longitude, 13, {
                clickable: true,
                showMarker: true,
                onClick: (lat, lng) => {
                    sightingLatitude.value = lat;
                    sightingLongitude.value = lng;
                }
            });
        }, 300);
    }


    function validateCoordinates(form) {
        const fields = [
            { input: form.elements.Latitude, min: -90, max: 90 },
            { input: form.elements.Longitude, min: -180, max: 180 }
        ];

        let isValid = true;

        for (const field of fields) {
            const input = field.input;
            const min = field.min;
            const max = field.max;

            const value = input.value.trim();
            const number = input.valueAsNumber;

            const isEmpty = value === '';
            const isNumber = Number.isFinite(number);
            const isInRange = number >= min && number <= max;

            const valid = !isEmpty && isNumber && isInRange;

            // Update input appearance
            input.classList.toggle('is-invalid', !valid);

            // Display validation message
            const error = form.querySelector(
                `[data-valmsg-for="${input.name}"]`
            );

            if (error) {
                if (isEmpty) {
                    error.textContent = `${input.name} is required.`;
                } else if (!isNumber) {
                    error.textContent = `${input.name} must be a valid number.`;
                } else if (!isInRange) {
                    error.textContent = `${input.name} must be between ${min} and ${max}.`;
                } else {
                    error.textContent = '';
                }
            }

            if (!valid) {
                isValid = false;
            }
        }

        return isValid;
    }


    async function submitSighting() {
        const form = document.getElementById('createSightingForm');
        if (!validateCoordinates(form)) return;

        const formData = new FormData(form);
        const response = await services.sightingService.create(formData);

        if (response.ok) {
            //alert('Sighting reported!');
            showToast('Sighting reported!');
            //location.reload();

            bootstrap.Modal
                .getInstance(document.getElementById('createPetSightingModal'))
                .hide();

            await services.onSaved?.();
        }
        else {
            const errors = await response.json();
            showValidationErrors(errors, 'createSightingForm');

            //alert(error.message);
        //    showToast(error.message, "error");
            showToast(errors.message ?? 'Fix validation errors', 'error');

        }
    }


    return {
        init,
        openModal,
        submitSighting
    };
})();

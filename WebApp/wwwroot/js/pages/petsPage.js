const PetsPage = (() => {
    let services;
    let searchTimeout;
    let currentPage = 1;

    function init(options = {}) {
        services = {
            petService: PetService,
            petModal: PetModal,
            petForm: PetForm,
            mapService: MapService,
            navigationHelper: NavigationHelper,
            isAuthenticated: options.isAuthenticated === true
        };

        PetForm.init({ petService: services.petService, onSaved: () => loadPetsPage(currentPage) });
        PetModal.init({
            petService: services.petService,
            petForm: PetForm,
            mapService: services.mapService
        });

        const params = new URLSearchParams(window.location.search);
        const search = params.get('search') || '';
        const requestedPage = Number.parseInt(params.get('page') || '1', 10);
        currentPage = Number.isFinite(requestedPage) && requestedPage > 0 ? requestedPage : 1;
        const searchInput = document.getElementById('petSearch');
        searchInput.value = search;
        searchInput.addEventListener('input', () => {
            clearTimeout(searchTimeout);
            searchTimeout = setTimeout(() => loadPetsPage(1), 300);
        });
    }

    function handleReportClick() {
        if (!services.isAuthenticated) {
            services.navigationHelper.goToLogin();
            return;
        }

        services.petModal.openCreateModal();
    }

    async function loadPetsPage(page = 1) {
        currentPage = page;
        const search = document.getElementById('petSearch').value;
        const url = new URL(window.location);
        url.searchParams.set('page', page);

        if (search) url.searchParams.set('search', search);
        else url.searchParams.delete('search');

        history.replaceState({}, '', url);
        const html = await services.petService.getFiltered(search, page);
        document.getElementById('updatePetListContainer').innerHTML = html;
    }

    return { init, handleReportClick, loadPetsPage };
})();
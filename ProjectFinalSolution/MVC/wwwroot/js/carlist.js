document.addEventListener('DOMContentLoaded', () => {
    const carListingsContainer = document.getElementById('carListings');
    const filterCheckboxes = document.querySelectorAll('.filter-checkbox');
    const priceRange = document.getElementById('priceRange');
    const priceRangeValueSpan = document.getElementById('priceRangeValue');
    const sortBySelect = document.getElementById('sortBy');
    const resultsCountSpan = document.getElementById('resultsCount');


    priceRangeValueSpan.textContent = `$${priceRange.value}`;

    fetchAndRender();

    filterCheckboxes.forEach(cb => cb.addEventListener('change', fetchAndRender));
    priceRange.addEventListener('input', () => {
        priceRangeValueSpan.textContent = `$${priceRange.value}`;
        fetchAndRender();
    });
    sortBySelect.addEventListener('change', fetchAndRender);

    async function fetchAndRender() {
        const url = `/Car/GetCars`;

        try {
            console.log('Fetching cars from:', url);
            const res = await fetch(url);

            if (!res.ok) {
                const errorText = await res.text();
                console.error('Server error:', res.status, errorText);
                throw new Error(`Server returned ${res.status}: ${errorText}`);
            }

            const cars = await res.json();
            console.log('Received cars:', cars);

            const colors = Array.from(document.querySelectorAll('input[id^="color"]:checked')).map(i => i.value);
            const types = Array.from(document.querySelectorAll('input[id^="type"]:checked')).map(i => i.value);
            const availabilityChecked = Array.from(document.querySelectorAll('input[id^="available"]:checked')).map(i => i.value);
            const planTypes = Array.from(document.querySelectorAll('input[id^="plan"]:checked')).map(i => i.value);
            const maxPrice = parseInt(priceRange.value);

            let filtered = cars.filter(c => {
                const price = c.pricingPlan?.pricePerUnit ?? Number.MAX_SAFE_INTEGER;
                const colorOk = colors.length ? colors.includes(c.color?.trim()) : true;
                const typeOk = types.length ? types.includes(c.type?.trim()) : true;
                const availOk = availabilityChecked.length ? availabilityChecked.includes(c.status?.trim()) : true;

                const carPlan = c.pricingPlan?.plan_type?.trim().toLowerCase();
                const planOk = planTypes.length
                    ? planTypes.some(p => p.trim().toLowerCase() === carPlan)
                    : true;

                const priceOk = price <= maxPrice;
                return colorOk && typeOk && availOk && planOk && priceOk;
            });

            const sortVal = sortBySelect.value;
            if (sortVal === 'priceLowHigh') filtered.sort((a, b) => (a.pricingPlan?.pricePerUnit || 0) - (b.pricingPlan?.pricePerUnit || 0));
            if (sortVal === 'priceHighLow') filtered.sort((a, b) => (b.pricingPlan?.pricePerUnit || 0) - (a.pricingPlan?.pricePerUnit || 0));

            renderCars(filtered);
        } catch (err) {
            console.error('Full error:', err);
            carListingsContainer.innerHTML = `<div class="alert alert-danger">Failed to load cars: ${err.message}</div>`;
        }
    }

    function renderCars(cars) {
        carListingsContainer.innerHTML = '';
        resultsCountSpan.innerHTML = `<strong>${cars.length} Cars found</strong>`;

        cars.forEach(car => {
            const price = car.pricingPlan?.pricePerUnit ?? 0;
            const planType = car.pricingPlan?.plan_type?.trim().toLowerCase();
            const unitLabel = planType === 'hourly' ? 'hour' : planType === 'daily' ? 'day' : 'unit';

            const firstImg = (car.images && car.images.length > 0)
                ? `http://localhost:5059/${car.images[0].replace(/^\/?carImages\//, 'carImages/')}`
                : 'https://via.placeholder.com/400x300?text=No+Image';
            console.log('Image path for car', car.model, car.images[0]);


            const col = document.createElement('div');
            col.className = 'col-12 mb-4';
            col.innerHTML = `
<div class="card h-100 border-0 shadow-sm">
    <div class="row g-0">
        <div class="col-md-5">
            <img src="${firstImg}" class="img-fluid rounded-start" style="height:100%;object-fit:cover" alt="${car.model}" 
                 onerror="this.src='https://via.placeholder.com/400x300?text=No+Image'" />
        </div>
        <div class="col-md-7">
            <div class="card-body d-flex flex-column justify-content-between h-100">
                <div>
                    <h5 class="card-title fw-bold mb-1">
                        <a href="/Car/Details?id=${car.id}" class="text-decoration-none">${car.model}</a> 
                        <span class="badge bg-secondary ms-2">${car.type}</span>
                    </h5>
                    <p class="text-muted small mb-2">${car.color}</p>
                    <p class="${car.status === 'Available' ? 'text-success' : 'text-muted'} small mb-2">
                        ${car.status === 'Available' ? 'Available' : 'Unavailable'}
                    </p>
                </div>
                <div class="text-end">
                    <p class="fs-5 fw-bold text-orange mb-1"> $${price}<small class="text-muted">/${unitLabel}</small></p>
                  ${(car.status === 'Available'
                    ? `<a href="/Car/Details?id=${car.id}" class="btn btn-sm btn-orange">Book Now</a>`
                    : `<button class="btn btn-sm btn-secondary" disabled>Unavailable</button>`)}
                </div>
            </div>
        </div>
    </div>
</div>
            `;
            carListingsContainer.appendChild(col);
        });
    }
});

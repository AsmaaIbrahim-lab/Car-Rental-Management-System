document.addEventListener("DOMContentLoaded", async () => {
    const id = window.carId;

    const currentImage = document.getElementById("currentImage");
    const thumbnails = document.getElementById("thumbnails");
    const carModel = document.getElementById("carModel");
    const carPrice = document.getElementById("carPrice");
    const carPriceUnit = document.getElementById("carPriceUnit");
    const carFeatures = document.getElementById("carFeatures");
    const availabilityBadge = document.getElementById("availabilityBadge");
    const relatedContainer = document.getElementById("relatedCars");

    try {
        const resCar = await fetch(`/Car/GetCarJson/${id}`);
        const car = await resCar.json();

        carModel.textContent = car.model;
        carPrice.textContent = `$${car.pricingPlan?.pricePerUnit ?? 0}`;
        carPriceUnit.textContent = car.pricingPlan?.plan_type?.toLowerCase() === "hourly" ? "/hour" : "/day";

        if (car.status === "Available") {
            availabilityBadge.textContent = "Available";
            availabilityBadge.className = "badge bg-success rounded-pill px-3 py-2";
        } else {
            availabilityBadge.textContent = "Unavailable";
            availabilityBadge.className = "badge bg-secondary rounded-pill px-3 py-2";
        }

        carFeatures.innerHTML = "";

        carFeatures.innerHTML += `
            <li class="col-md-6 mb-2"><strong>Type:</strong> ${car.type}</li>
            <li class="col-md-6 mb-2"><strong>Plan:</strong> ${car.pricingPlan?.plan_type ?? "-"}</li>
            <li class="col-md-6 mb-2"><strong>Color:</strong> ${car.color}</li>
            <li class="col-12 mb-2"><strong>Description:</strong> ${car.describtion}</li>
        `;

        (car.features ?? []).forEach((f) => {
            carFeatures.innerHTML += `
                <li class="col-md-6 mb-2">
                    <i class="bi bi-check-circle-fill text-success me-2"></i>${f}
                </li>`;
        });

        const resImages = await fetch(`/Car/Images/${id}`);
        const images = (await resImages.json()).imagePath ?? [];

        if (images.length > 0) {
            currentImage.src = `http://localhost:5059${images[0]}`;
        }

        thumbnails.innerHTML = "";
        images.forEach((img, index) => {
            const thumb = document.createElement("div");
            thumb.className = "col-3";
            thumb.innerHTML = `
                <img src="http://localhost:5059${img}" 
                     class="img-fluid thumb-img ${index === 0 ? "active-thumb" : ""}" />
            `;
            thumbnails.appendChild(thumb);

            thumb.addEventListener("click", () => {
                currentImage.src = `http://localhost:5059${img}`;
                document.querySelectorAll(".thumb-img").forEach(t => t.classList.remove("active-thumb"));
                thumb.querySelector("img").classList.add("active-thumb");
            });
        });

        const resAllCars = await fetch(`/Car/GetCars`);
        const allCars = await resAllCars.json();

        const shuffled = allCars.sort(() => 0.5 - Math.random());
        const randomCars = shuffled.slice(0, 4);
     

        relatedContainer.innerHTML = "";

        randomCars.forEach((c) => {
            const unit =
                c.pricingPlan?.plan_type?.toLowerCase() === "hourly"
                    ? "/hour"
                    : "/day";

            relatedContainer.innerHTML += `
        <div class="col-md-3">
            <a href="/Car/Details?id=${c.id}" class="text-decoration-none text-dark">
                <div class="card shadow-sm">
                    <img src="http://localhost:5059${c.images?.[0] ?? '/carImages/placeholder.jpg'}"
                         class="card-img-top" style="height:150px; object-fit:cover;">
                    <div class="card-body">
                        <h6 class="fw-bold mb-1">${c.model}</h6>
                        <p class="text-muted mb-1">${c.type}</p>
                        <p class="fw-bold text-primary">
                            $${c.pricingPlan?.pricePerUnit ?? 0} ${unit}
                        </p>
                    </div>
                </div>
            </a>
        </div>
    `;
        });
        document.querySelector('.book-now-btn')?.addEventListener('click', () => {
            const selectedCar = {
                id: car.id,
                model: car.model,
                type: car.type,
                color: car.color,
                pricePerUnit: car.pricingPlan?.pricePerUnit ?? 0,
                unit: car.pricingPlan?.plan_type?.toLowerCase() === "hourly" ? "/hour" : "/day",
                imageUrl: images?.[0] ? `http://localhost:5059${images[0]}` : ""
            };

            localStorage.setItem('selectedCar', JSON.stringify(selectedCar));
        });

    } catch (error) {
        console.error(error);
        alert("Error loading car details.");
    }
});

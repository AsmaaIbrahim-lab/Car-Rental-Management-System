document.addEventListener('DOMContentLoaded', () => {
    setupImagePreview();
});
function setupImagePreview() {
    const imageInput = document.getElementById('car-images');
    imageInput.addEventListener('change', (e) => {
        const files = e.target.files;
        const previewContainer = document.getElementById('image-preview-container');
        const errorDiv = document.getElementById('image-error');

        // Validate exactly 4 images
        if (files.length !== 4) {
            imageInput.classList.add('is-invalid');
            errorDiv.textContent = `Please select exactly 4 images (you selected ${files.length})`;
            previewContainer.innerHTML = '<p class="text-center text-danger mb-0"><i class="fas fa-exclamation-triangle"></i> You must select exactly 4 images</p>';
            return;
        }

        imageInput.classList.remove('is-invalid');
        previewContainer.innerHTML = '<div class="row g-3">';

        Array.from(files).forEach((file, index) => {
            const reader = new FileReader();
            reader.onload = (e) => {
                const col = document.createElement('div');
                col.className = 'col-md-6';
                col.innerHTML = `
                    <div class="position-relative">
                        <img src="${e.target.result}" class="preview-image" alt="Preview ${index + 1}">
                        <div class="position-absolute top-0 start-0 bg-primary text-white px-2 py-1 m-2 rounded">
                            Image ${index + 1}
                        </div>
                    </div>
                    <small class="d-block text-muted mt-1">${file.name}</small>
                `;
                previewContainer.appendChild(col);
            };
            reader.readAsDataURL(file);
        });
    });
}

async function submitCar() {
    const form = document.getElementById('add-car-form');
    const imageInput = document.getElementById('car-images');

    
    if (!form.checkValidity()) {
        form.classList.add('was-validated');
        return;
    }

    if (imageInput.files.length !== 4) {
        imageInput.classList.add('is-invalid');
        document.getElementById('image-error').textContent = `Please select exactly 4 images (you selected ${imageInput.files.length})`;
        return;
    }

    const formData = new FormData();
    formData.append('Model', document.getElementById('car-model').value);
    formData.append('Number', document.getElementById('car-number').value);
    formData.append('Color', document.getElementById('car-color').value);
    formData.append('Type', document.getElementById('car-type').value);
    formData.append('Status', document.getElementById('car-status').value);
    formData.append('Location', document.getElementById('car-location').value);
    formData.append('ImageType', document.getElementById('car-image-type').value);
    formData.append('Describtion', document.getElementById('car-description').value);
   
    const planId = document.getElementById('car-plan').value;
    if (planId) {
        formData.append('PlanId', planId);
        
    }

    const images = imageInput.files;
    for (let i = 0; i < images.length; i++) {
        formData.append('Images', images[i]);
    }

    const btn = event.target;
    const originalText = btn.innerHTML;
    btn.disabled = true;
    btn.innerHTML = '<i class="fas fa-spinner fa-spin"></i> Adding Car...';

    try {
        const res = await fetch('/Car/Create', {
            method: 'POST',
            body: formData
        });

        if (!res.ok) {
            const error = await res.text();
            throw new Error(error);
        }

        alert('Car added successfully! It will appear in the car list.');

        // Reset form
        form.reset();
        form.classList.remove('was-validated');
        document.getElementById('image-preview-container').innerHTML = '<p class="text-center text-muted mb-0">Image previews will appear here</p>';

        setTimeout(() => {
            window.location.href = '/Car/Index';
        }, 1500);

    } catch (error) {
        console.error('Error adding car:', error);
        alert('Failed to add car: ' + error.message);
    } finally {
        btn.disabled = false;
        btn.innerHTML = originalText;
    }
}
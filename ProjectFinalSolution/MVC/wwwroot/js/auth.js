const container = document.getElementById("form-container");
function loadLogin() {
    container.innerHTML = `
        <h2 class="mb-4 text-center">Login</h2>
        <div class="mb-3">
            <input id="login-email" type="email" class="form-control" placeholder="Email Address">
            <div class="invalid-feedback">Email is required</div>
        </div>
        <div class="mb-3">
            <input id="login-password" type="password" class="form-control" placeholder="Password">
            <div class="invalid-feedback">Password is required</div>
        </div>
        <button class="btn btn-orange w-100 mb-3" onclick="submitLogin()">Login</button>
        <span class="switch" onclick="loadRegister()">Don't have an account? Create one</span>
    `;

    ["login-email", "login-password"].forEach(id => {
        document.getElementById(id).addEventListener("input", () => {
            document.getElementById(id).classList.remove("is-invalid");
        });
    });
}
function loadRegister() {
    const cities = ["Cairo", "Alexandria", "Giza", "Luxor", "Aswan", "Suez", "PortSaid", "Ismailia", "SharmElSheikh", "Hurghada", "Tanta", "Mansoura", "Zagazig", "Damanhour", "Asyut", "Sohag", "Minya", "BeniSuef", "Fayoum", "KafrElSheikh", "Damietta", "Qena", "Matrouh", "RedSea", "NorthSinai", "SouthSinai", "Qalyubia", "Monufia", "Beheira", "Sharqia", "Gharbia"];

    container.innerHTML = `
        <h2 class="mb-4 text-center">Create Account</h2>
        <div class="row g-3">
            <div class="col-md-6">
                <input id="reg-username" type="text" class="form-control" placeholder="Full Name">
                <div class="invalid-feedback">Full name is required</div>
            </div>
            <div class="col-md-6">
                <input id="reg-email" type="email" class="form-control" placeholder="Email">
                <div class="invalid-feedback">Email is required</div>
            </div>
            <div class="col-md-6">
                <input id="reg-password" type="password" class="form-control" placeholder="Password">
                <div class="invalid-feedback">Password is required</div>
            </div>
            <div class="col-md-6">
                <input id="reg-phone" type="tel" class="form-control" placeholder="Phone Number">
                <div class="invalid-feedback">Phone number is required</div>
            </div>
            <div class="col-md-6">
    <label for="reg-dob" class="form-label">Date of Birth</label>
    <input id="reg-dob" type="date" class="form-control">
    <div class="invalid-feedback">Date of Birth is required</div>
</div>
            <div class="col-md-6">
                <select id="reg-gender" class="form-select">
                    <option value="">Select Gender</option>
                    <option value="Male">Male</option>
                    <option value="Female">Female</option>
                </select>
                <div class="invalid-feedback">Gender is required</div>
            </div>
            <div class="col-md-6">
                <input id="reg-license" type="text" class="form-control" placeholder="License Number">
                <div class="invalid-feedback">License number is required</div>
            </div>
            <div class="col-md-6">
    <label for="reg-expiry" class="form-label">License Expiry Date</label>
    <input id="reg-expiry" type="date" class="form-control">
    <div class="invalid-feedback">Expiry date is required</div>
</div>

            <div class="col-md-6">
                <input id="reg-licensetype" type="text" class="form-control" placeholder="License Type">
                <div class="invalid-feedback">License type is required</div>
            </div>
            <div class="col-md-6">
                <select id="reg-city" class="form-select">
                    <option value="">Select City</option>
                    ${cities.map(c => `<option value="${c}">${c}</option>`).join('')}
                </select>
                <div class="invalid-feedback">City is required</div>
            </div>
            <div class="col-md-6">
                <input id="reg-country" type="text" class="form-control" value="Egypt">
                <div class="invalid-feedback">Country is required</div>
            </div>
            <div class="col-md-6">
                <select id="reg-role" class="form-select">
                    <option value="">Select Role</option>
                    <option value="Customer">Customer</option>
                    <option value="CarOwner">CarOwner</option>
                    <option value="Admin">Admin</option>
                </select>
                <div class="invalid-feedback">Role is required</div>
            </div>
        </div>
        <button class="btn btn-orange w-100 mt-3" onclick="submitRegister()">Register</button>
        <span class="switch mt-2" onclick="loadLogin()">Already have an account? Login</span>
    `;

    const fields = ["reg-username", "reg-email", "reg-password", "reg-phone", "reg-dob", "reg-gender", "reg-license", "reg-expiry", "reg-licensetype", "reg-city", "reg-country", "reg-role"];
    fields.forEach(id => {
        const el = document.getElementById(id);
        el.addEventListener("input", () => el.classList.remove("is-invalid"));
        el.addEventListener("change", () => el.classList.remove("is-invalid"));
    });
}
function validateInput(id) {
    const input = document.getElementById(id);
    if (!input.value.trim()) {
        input.classList.add("is-invalid");
        return false;
    }
    input.classList.remove("is-invalid");
    return true;
}
async function submitLogin() {
    const valid = validateInput("login-email") & validateInput("login-password");
    if (!valid) return;

    const model = {
        Email: document.getElementById("login-email").value,
        Password: document.getElementById("login-password").value
    };

    const res = await fetch("/Auth/Login", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(model)
    });

    if (!res.ok) return alert("Login failed");

    const data = await res.json();

    if (data.role === "CarOwner") {
        window.location.href = "/CarOwner/MyCars";
    } else if (data.role === "Customer") {
        window.location.href = "/Home/Index";
    } else if (data.role === "Admin") {
        window.location.href = "/Home/Index";
    } else {
        window.location.href = "/Home/Index";
    }
}

async function submitRegister() {
    const fields = ["reg-username", "reg-email", "reg-password", "reg-phone", "reg-dob", "reg-gender", "reg-license", "reg-expiry", "reg-licensetype", "reg-city", "reg-country", "reg-role"];
    const valid = fields.reduce((acc, id) => acc & validateInput(id), true);
    if (!valid) return;

    const model = {
        userName: document.getElementById("reg-username").value,
        email: document.getElementById("reg-email").value,
        password: document.getElementById("reg-password").value,
        dateOfBirth: document.getElementById("reg-dob").value,
        gender: document.getElementById("reg-gender").value,
        licenseNumber: document.getElementById("reg-license").value,
        expiryDate: document.getElementById("reg-expiry").value,
        licenseType: document.getElementById("reg-licensetype").value,
        phoneNumber: document.getElementById("reg-phone").value,
        city: document.getElementById("reg-city").value,
        country: document.getElementById("reg-country").value,
        role: document.getElementById("reg-role").value
    };

    const res = await fetch("/Auth/Register", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(model)
    });

    if (!res.ok) {
        const error = await res.text();
        console.error("Registration error:", error);
        return alert("Registration failed. Check console for details.");
    }

    alert("Registration successful! Please login.");
    loadLogin();
}


loadLogin();
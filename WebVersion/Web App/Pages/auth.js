import { login, logout, isLoggedIn, getAccessToken } from  "../services/authService.js";

function initLoginPage() {
    const UI = {
        btnLogin: document.getElementById("btnLogin"),
        form: document.getElementById("loginForm"),
        userName: document.getElementById("userName"),
        password: document.getElementById("password"),
        errorMessage: document.getElementById("errorMessage")
    }

    UI.form.addEventListener("submit", async (e) => {
        e.preventDefault()
       let response = await login(UI.userName.value ,UI.password.value);
       if(response.success)
        {
           window.location.href = "dashboard.html"
           return;
        }    
        else
        {
            UI.errorMessage.textContent = response.error ?? "Login failed. Please try again.";
            UI.errorMessage.classList.remove("hidden");
        }
    })
}

initLoginPage()
import { isLoggedIn, logout, getUserName,getUserRole } from "../services/authService.js";
import { store } from "../State/store.js";
import { initProductsPage } from "./products.js";
import { renderOrders } from "./orders.js";
import { initUsersPage } from "./users.js";

async function init() {
  const dropdownMenu = document.getElementById("dropdownMenu");
  const hamburger = document.querySelector(".hamburger");
  const hamburgerBtn = document.getElementById("hamburgerBtn");
  const btnLogout = document.getElementById("btnLogout");
  const btnMobileLogout = document.getElementById("btnMobileLogout");
  const userName = document.getElementById("userName");
  const userRole = document.getElementById("userRole");
  const usersList = document.getElementById("users");

  console.log({
  dropdownMenu,
  hamburger,
  hamburgerBtn,
  btnLogout,
  btnMobileLogout,
  app: document.getElementById("app"),
  userName,
  userRole
  });
  
  if (!isLoggedIn()) {
    logout();
    window.location.href = "index.html";
    return;
  }
  
  if (userName) userName.textContent = getUserName();
  if (userRole) userRole.textContent = getUserRole();
  if(getUserRole().toLowerCase() !=="admin")
  {
    usersList.remove();
  }
  
  hamburgerBtn.addEventListener("click", function () {
    dropdownMenu.classList.toggle("show");
  });

  document.addEventListener("click", function (event) {
    const clickedInside = hamburger.contains(event.target);

    if (!clickedInside) {
      dropdownMenu.classList.remove("show");
    }
  });

  btnLogout.addEventListener("click", appLogout);
  btnMobileLogout.addEventListener("click", appLogout);

  await router();
}

async function appLogout() {
  await logout();
  window.location.href = "index.html";
}

async function router() {
  const hash = window.location.hash.substring(1) || "products";
  const views = document.querySelectorAll(".side-option");
  const activeLink = document.querySelector(`.sidebar-nav a[href="#${hash}"]`);
  const app = document.getElementById("app");

  views.forEach((view) => {
    view.classList.remove("active");
  });

  if (activeLink) activeLink.classList.add("active");

  store.UI.app = app; //shared area for rendering


  switch (hash) {
    case "products": {
      await initProductsPage(app);
      break;
    }
    case "orders": {
      renderOrders(app);
      break;
    }
    case "users": {
      initUsersPage(app);

      break;
    }
  }
}

window.addEventListener("hashchange", router);

init();

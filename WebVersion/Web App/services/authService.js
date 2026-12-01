import { login as apiLogin, logout as apiLogout } from "../api/auth.js";

async function login(userName, password) {
  let response = await apiLogin(userName, password);

  if (response.success) {
    localStorage.setItem("userName", userName);
    localStorage.setItem("accessToken", response.data.accessToken);
    localStorage.setItem("refreshToken", response.data.refreshToken);
    localStorage.setItem("userRole", response.data.userRole);
    return { success: true, error: "" };
  }
  else 
    return { success: false, error: response.error ?? response.error.message };
}

async function logout() {
  let response = await apiLogout();

  localStorage.removeItem("accessToken");
  localStorage.removeItem("refreshToken");
  localStorage.removeItem("userName");
  localStorage.removeItem("userRole");

  return response;
}

function isLoggedIn() {
  return (
    localStorage.getItem("refreshToken") !== null && getAccessToken() !== null
  );
}

function getAccessToken() {
  return localStorage.getItem("accessToken");
}

function getUserName() {
  return localStorage.getItem("userName");
}
function getUserRole()
{
 return localStorage.getItem("userRole"); 
}

export { login, logout, isLoggedIn, getAccessToken, getUserName, getUserRole };

import { request } from "./client.js";

async function login(userName, password) {
  return await request("/auth/login", {
    method: "POST",
    body: { userName: userName, password: password },
  });
}
async function logout() {
  let userName = localStorage.getItem("userName");
  let refreshToken = localStorage.getItem("refreshToken");

  return await request("/auth/logout", {
    method: "POST",
    body: { refreshToken: refreshToken, userName: userName },
  });
}


export {login,logout};
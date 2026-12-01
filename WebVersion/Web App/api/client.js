const BASE_URL = "https://localhost:7265/api";

async function request(endpoint, options = {}, isRetry = false) {
  let url;

  if (endpoint) url = BASE_URL + endpoint;
  else return;
  
  if (options.query) {
    const queryString = new URLSearchParams(options.query).toString();
    if (queryString) url += `?${queryString}`;
  }

  let headers = { "Content-Type": "application/json" };

  let accessToken = localStorage.getItem("accessToken");

  if (accessToken) {
    headers["Authorization"] = `Bearer ${accessToken}`;
  }
  let response;

  try {
    response = await fetch(url, {
      method: options.method ?? "GET",
      headers: headers,
      body: options.body == null ? undefined : JSON.stringify(options.body),
    });
  } catch (e) {
    //log later
    return { success: false, error: "Server Network error", status: 0 };
  }

  if (!isRetry && response.status === 401) {
    const refreshed = await refreshToken();
    if (refreshed) return await request(endpoint, options, true);
    else {
      localStorage.removeItem("accessToken");
      localStorage.removeItem("refreshToken");
      localStorage.removeItem("userName");
      localStorage.removeItem("userRole");
      return {
        success: false,
        data: null,
        error: "No Token Access",
        status: response.status,
      };
    }
  }
  let _data;
  try {
  const text = await response.text();
  _data = text ? JSON.parse(text) : null;
} catch {
  _data = null;
}

  if (response.ok)
    return { success: true, data: _data, error: "", status: response.status };
  else if( response.status === 404)
    return { success: true, data: [], error: "No Data Found", status: response.status };
  else
    return {
      success: false,
      data: null,
      error: _data,
      status: response.status,
    };
}

async function refreshToken() {
  const userName = localStorage.getItem("userName");
  const refreshToken = localStorage.getItem("refreshToken");

  let response = await fetch(BASE_URL + "/auth/refresh", {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ userName: userName, refreshToken: refreshToken }),
  });

  if (response.ok) {
    try {
      let _data = await response.json();
      localStorage.setItem("refreshToken", _data.refreshToken);
      localStorage.setItem("accessToken", _data.accessToken);
      return true;
    } catch (e) {
      //log later
      return false;
    }
  } else return false;
}

export { request };

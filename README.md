# 🧠 Products & Orders — Learning by Building

This repository captures my journey from building a working application to thinking more deliberately about architecture and user experience.

I started with a console client backed by an ASP.NET Core API. Building that first version helped me practice separating responsibilities across the client, API, business logic, and data access. In the second version, I kept the layered backend approach and built a browser-based application, using the work to improve my frontend skills with HTML, CSS, and JavaScript.

The project manages products, orders, and users. Its main value for me is the learning and iteration behind the two versions.

---

## 🧱 Server Side — Clear Responsibilities

Both versions include an ASP.NET Core Web API and supporting .NET projects organized into layers:

- **Data Access** — connects to SQL Server and reads or persists application data.
- **Business Logic** — coordinates domain operations and business rules.
- **Contracts** — defines entities and data-transfer types used across layers.
- **API** — exposes HTTP endpoints and handles authentication and authorization.

The API supports product, order, user, and authentication operations. It uses JWT access tokens and refresh tokens, and includes authorization for user-owned resources and administrator operations. The backend also configures HTTPS redirection, CORS, rate limiting, and structured logging to the console and SQL Server.

---

## 🖥️ Version 1 — Console Application

The first client is a C# console application in `ConsoleVersion/Client Side`. It communicates with the API using `HttpClient` and provides menu-driven screens for signing in, browsing and managing products and orders, and browsing users.

The client separates screen behavior from its HTTP API implementations. It uses interfaces for the client services, dependency injection to wire them together, and a custom `DelegatingHandler` to attach authentication information to requests. This gave me a practical way to learn how a client can stay organized even when its interface runs in a terminal.

### Request flow

```text
Console screen
    → client interface and HTTP implementation
    → authentication handler
    → ASP.NET Core API
    → business logic
    → data access
    → SQL Server
```

---

## 🌐 Version 2 — Web Application

The second client is a browser-based application in `WebVersion/Web App`. Building it was an opportunity to improve my frontend skills and apply them to a complete management interface.

The frontend is built with HTML, CSS, and JavaScript. It includes a login page and dashboard, with separate JavaScript modules for API calls, services, page behavior, and UI rendering. The dashboard supports product, order, and user workflows; the product view also includes pagination and summary information.

The browser client calls the version 2 ASP.NET Core API. Keeping the frontend code divided by responsibility helped me practice structuring a larger client-side application instead of placing all behavior in one page or script.

---

## 🔁 What Changed Between the Versions

| Area | Version 1: Console | Version 2: Web |
| --- | --- | --- |
| User interface | Menu-driven C# terminal screens | Browser dashboard built with HTML, CSS, and JavaScript |
| Main learning focus | Client/API communication, interfaces, dependency injection, and async HTTP calls | Frontend structure, styling, browser interactions, and integrating the UI with the API |
| Backend | ASP.NET Core API with layered supporting projects | ASP.NET Core API with layered supporting projects and web-facing features such as product pagination and summaries |

The second version builds on the first project's API and architecture concepts while moving the user experience into the browser. It let me continue learning on both sides of the application, with a particular focus on frontend development.

---

## 🛠️ Technologies

- C# and .NET 8
- ASP.NET Core Web API
- SQL Server
- HTML, CSS, and JavaScript for the web client
- JWT authentication and refresh tokens
- Dependency injection and `HttpClient`
- Serilog structured logging

---

## 🚀 Run Locally

### Prerequisites

- .NET 8 SDK
- SQL Server with an `OrdersManagment` database and the schema expected by the data-access code
- A `JWT_SECRET_KEY` environment variable for signing tokens
- A modern browser and local static file server to run the web client

Each API project reads its SQL Server connection string from `DefaultConnection` in its `appsettings.json`. Update the selected version's configuration for your local database. Do not commit real credentials or token-signing secrets.

### Console version

1. Configure the database connection string and `JWT_SECRET_KEY` for the API in `ConsoleVersion/Server Side/API_Management`.
2. From the repository root, start the API with its HTTPS profile:

   ```powershell
   dotnet run --project "ConsoleVersion/Server Side/API_Management/API_Management.csproj" --launch-profile https
   ```

   The included profile uses `https://localhost:7265`, which is the API URL configured in the console client.
3. In a second terminal, start the client:

   ```powershell
   dotnet run --project "ConsoleVersion/Client Side/ClientSideManagment.csproj"
   ```

4. Sign in with an account already present in the database and use the console menus.

### Web version

1. Configure the database connection string and `JWT_SECRET_KEY` for the API in `WebVersion/Server Side/API_Management`.
2. From the repository root, start the API with its HTTPS profile:

   ```powershell
   dotnet run --project "WebVersion/Server Side/API_Management/API_Management.csproj" --launch-profile https
   ```

3. Serve the files in `WebVersion/Web App` using a local static HTTP server, then open `index.html` through that server. The API CORS policy includes common development origins such as `http://localhost:5500`; adjust the policy if your static server uses a different origin.
4. Sign in with an account already present in the database.

The web client's API base URL is set to `https://localhost:7265/api` in `WebVersion/Web App/api/client.js`. If the API runs at a different URL, update that setting and allow the frontend origin in the API's CORS policy. Swagger is available at `https://localhost:7265/swagger` when the API runs in Development.

---

## 📂 Repository Layout

```text
ConsoleVersion/
  Client Side/                 C# console client
  Server Side/                 API and supporting .NET projects

WebVersion/
  Web App/                     HTML, CSS, and JavaScript browser client
  Server Side/                 API and supporting .NET projects
```

---

## 🎯 Why This Project Matters to Me

This project gave me a place to learn by building, notice where responsibilities needed clearer boundaries, and carry those lessons into another version. The console application helped me practice client-server communication and layered design. The web application helped me grow my frontend skills and bring the same product and order workflows to a browser interface.

For me, the journey is from writing code that works to building applications whose structure and user experience make sense.

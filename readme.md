# 🧠 Products & Orders — Learning by Building

This project represents my journey from writing working code  
to designing systems with real architecture in mind.

It started as a simple RESTful API for learning purposes.  
Then I rebuilt it in Version 2 to introduce proper security and structured client-server communication.

---

## 🧱 Server Side Architecture

The backend is structured into clear layers:

- **DAL** – Handles database access only  
- **BL** – Contains business rules and validations  
- **DTO / Contracts** – Clean object exchange between layers  

In Version 2, I added:

- JWT Authentication
- Role-Based Authorization (Admin / Customer)
- HTTPS Redirection
- CORS Configuration
- Environment Variable for Secret Key
- Structured logging with DI
- Monitoring with Grafana

The API moved from being just functional  
to being secure and role-aware.

---

### 📂 Server Structure

<img width="924" height="762" alt="image" src="https://github.com/user-attachments/assets/69c01b6d-d9ec-47d9-be3b-a1f36903d8ec" />

---

## 🖥️ Client Side Architecture

The client is a Console Application, but designed with clean architecture.

Instead of attaching JWT manually to every request, I implemented:

- `IHttpClientFactory`
- Typed HttpClients
- Custom `DelegatingHandler` (AuthHandler)
- Centralized JWT injection & refresh logic
- Dependency Injection configuration

### Request Flow

Screen  
→ Interface (IUser / IProduct / IOrder / IUserManagement)  
→ HttpClient  
→ AuthHandler (adds JWT automatically)  
→ ASP.NET API  
→ Response back to Screen  

This keeps:

- UI clean  
- Token logic centralized  
- No duplicated headers  
- Clear separation of concerns  

---

### 📂 Client Structure

<img width="994" height="763" alt="image" src="https://github.com/user-attachments/assets/6510c4d2-2423-4219-ab9e-a909bfe6fdbb" />


---

## ⏱️ Time & Iteration

Initial Version: 2 days  
Version 2 Renovation: 2 additional days  

Most of the time was spent redesigning parts of the system  
after realizing responsibilities were mixed.

That refactoring process was intentional and valuable.

---

## 🚀 Vision

This console client is a foundation.

The next step is to evolve it into a Web Application  
and enhance monitoring, security, and scalability.

---

## 🎯 Why This Project Matters

The system only manages:

- Products
- Orders

But the real focus is:

- Architecture
- Security
- Clean layering
- Proper HTTP pipeline design

This project reflects my transition from:

Writing code that works  
to  
Designing systems that make sense.

# 🧠 Products & Orders — Learning by Building

This repository represents a **learning journey**, not just a CRUD project.

I built this project to move from *theoretical knowledge* to *real software architecture thinking* by intentionally separating responsibilities and rebuilding the system multiple times until the design truly made sense.

---

## 🧱 Server Side — From Database to REST API

On the server side, the application is structured into clear layers:

### Data Access Layer (DAL)
- Handles all database connections and queries
- Returns data without applying business rules

### Business Logic Layer (BL)
- Contains validation and business rules
- References the DAL to retrieve and persist data
- Keeps logic isolated from storage details

### Contract / DTO Layer
- Used to exchange objects instead of long parameter lists
- Makes method calls cleaner, safer, and easier to evolve

This separation helped me understand **why architecture matters**, not just how to write working code.

---

## 🌐 RESTful API — First Real Hands-On Experience

This was my **first practical RESTful API** after completing an introductory REST course.

The API:
- Exposes Products and Orders
- Uses clear request/response models
- Returns structured results instead of uncontrolled exceptions

> ⚠️ **Important Note**  
> This project does **not** implement authentication, authorization, tokens, caching, or security hardening.  
> The goal was to apply what I learned in practice, not to build a production-ready system.

---

## ⏱️ Asynchronous Programming — From Avoidance to Understanding

Although I understood async programming conceptually, I used to avoid it because it felt complex.

Through this project, I learned that:
- `async/await` is natural for I/O and database operations
- It simplifies flow instead of complicating it
- It is essential even in Console Applications

Most async behavior happens behind the scenes — but it is there, and it matters.

---

## 🖥️ Client Side — UI Without Complexity

Even though this is a **Console Application**, the UI is treated as a real layer:

- UI responsibilities are separated into screens
- Input/output logic is extracted into UI helpers
- The main entry point remains small and readable

This keeps the UI simple and makes it scalable to other platforms (desktop or web).

---

## 🧩 Interfaces as Contracts

Interfaces such as `IProduct` and `IOrder` are used as **contracts** between:

- API client implementations
- UI layers

This approach ensures the UI depends on abstractions, not implementations, making the system easier to maintain, test, and extend.

---

## 🧠 Why This Project Matters

The system contains only two core domains:
- Products
- Orders

However, the real value lies in the **architecture**, not the features.

This project helped me shift from:
> *Writing code that works*  
to  
> *Designing software that makes sense*

---

## ⏳ Time & Iteration

This project took **two days**.

While that may seem long for a small system, the time included:
- Learning and understanding concepts
- Applying them in practice
- Rebuilding the project twice after mixing responsibilities and increasing complexity

That iteration process was intentional and valuable.

---

## ✅ Final Thoughts

This repository represents:
- Learning by doing
- Making mistakes and refactoring
- Understanding **why** things are done, not just **how**

And for me, that is real progress.

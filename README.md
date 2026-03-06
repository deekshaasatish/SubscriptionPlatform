# Subscription Platform

Production-ready subscription-based e-commerce platform with a modular C# backend (REST APIs, SOLID design) and a React frontend.

- **Backend:** ASP.NET Core 8, REST APIs for plans and subscriptions, business logic (subscribe, cancel, validation).
- **Architecture:** Modular layers (Api, Core, Services); interfaces and dependency injection.
- **Frontend:** React + Vite, lists plans and supports subscribing via the API.

---

## What It Does

- **Plans:** GET all plans, GET plan by ID. Seed data: Basic, Pro, Enterprise.
- **Subscriptions:** Subscribe (user + plan), cancel, list by user. Business rules: plan must exist and be active; no duplicate active subscription per user per plan.
- **REST API:** `GET /api/plans`, `GET /api/plans/{id}`, `GET /api/subscriptions/user/{userId}`, `POST /api/subscriptions`, `POST /api/subscriptions/{id}/cancel`.

---

## How to Run

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Node.js 18+

### Backend (C# API)

```bash
cd src/FiniteLoop.Api
dotnet run
```

API: **http://localhost:5000**  
Swagger: **http://localhost:5000/swagger**

### Frontend (React)

In a new terminal:

```bash
cd frontend
npm install
npm run dev
```

App: **http://localhost:5174** (proxies `/api` to the backend).

---

## Project Structure

```
├── src/
│   ├── FiniteLoop.Api/           # REST API, controllers, DI
│   │   ├── Controllers/
│   │   └── Program.cs
│   ├── FiniteLoop.Core/          # Models, interfaces
│   │   ├── Models/
│   │   └── Interfaces/
│   └── FiniteLoop.Services/      # Business logic
│       ├── PlanService.cs
│       └── SubscriptionService.cs
├── frontend/
└── FiniteLoop.sln
```

---

## Architecture Notes

- **REST:** Controllers expose HTTP verbs and routes; status codes and JSON represent results.
- **Modular backend:** Api (HTTP), Core (models/interfaces), Services (business logic). Services are testable and swappable.
- **SOLID:** Single responsibility per service; dependency inversion via interfaces and DI in `Program.cs`.
- **Business logic:** Subscription rules (plan validation, no duplicate active subscriptions) live in `SubscriptionService`; controllers stay thin.

---

## License

MIT

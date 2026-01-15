# Expense Tracker

A secure, production-ready **expense tracking application** built with **ASP.NET Core (.NET 8)**.  
This project focuses on clean backend architecture, authentication, and user-scoped data access, with a frontend and cloud deployment planned next.

---

## 🚀 Features

### Authentication & Security
- JWT-based authentication (Register / Login)
- Secure password hashing using BCrypt
- User-scoped access to all expense data
- Centralised error handling using Problem Details
- Rate limiting for auth and write operations

### Expense Management
- Create, read, update, and delete expenses (CRUD)
- Expenses strictly scoped to the logged-in user
- Pagination and filtering (date range, category)
- Monthly and category-based expense summaries

### Architecture & Code Quality
- Minimal APIs with **modular endpoint structure**
- Clear separation of concerns (API / Domain / Infrastructure)
- Entity Framework Core with SQL Server
- FluentValidation for request validation
- Clean, production-oriented project structure

---

## 🛠 Tech Stack

**Backend**
- ASP.NET Core (.NET 8)
- Entity Framework Core
- SQL Server
- JWT Authentication
- FluentValidation
- BCrypt

**Tooling**
- Swagger / OpenAPI
- Git & GitHub/GitLab
- Azure Data Studio (database management)
---

## 🔐 Authentication Flow (High Level)

1. User registers or logs in via `/auth/register` or `/auth/login`
2. Server returns a JWT token
3. Client sends the token in the `Authorization` header:
Authorization: Bearer <token>
4. All expense and reporting endpoints require authentication
5. User identity is resolved from JWT claims

---

## 🧪 API Access

- Swagger UI available in **Development** mode
- All expense and reporting endpoints require authentication
- Anonymous access is limited to health checks and auth endpoints

---

## ⚙️ Configuration

Sensitive configuration such as:
- Database connection strings
- JWT secret keys

are stored in environment-specific `appsettings` files and **not committed to Git**.

---

## 📌 Current Status

✅ Backend complete and refactored  
🚧 Frontend (React) in progress  
🚧 Cloud deployment planned (Azure)

---

## 🔮 Planned Enhancements

- Frontend UI (React)
- Role-based access (Admin / User)
- Dockerisation
- CI/CD pipeline
- Cloud deployment
- Analytics & charts
---

## 📄 License

This project is for educational and portfolio purposes.


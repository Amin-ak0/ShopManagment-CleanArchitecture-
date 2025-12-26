# 🛒 Shop Management System

A sample shop management system built with ASP.NET Core using Clean Architecture and CQRS.

## 🚀 Technologies
- ASP.NET Core Web API
- Razor Pages (Client)
- Entity Framework Core
- MediatR (CQRS)
- SQL Server
- JWT Authentication

## 🧱 Architecture
This project follows Clean Architecture principles:

- **Domain**: Core entities and business rules
- **Application**: CQRS, commands, queries, validators, interfaces
- **Infrastructure**: Database access, repositories, security, JWT
- **Api**: Controllers, middleware, authentication
- **Client**: Razor Pages UI communicating with API via HTTP

## 🔐 Security
- Password hashing (no plain text passwords)
- JWT-based authentication
- Environment variables for sensitive data
- Separation of concerns between Client and API

## ⚙️ How to Run
1. Set environment variables:
   - `JWT_KEY`
   - `ConnectionStrings__Default`

2. Run database migrations

3. Run both **Api** and **Client** projects

## ✨ Features
- User registration and login
- JWT authentication
- Product management
- Order management
- Secure API endpoints

## 📌 Notes
This project is built for learning and demonstration purposes.



# OnlineShop API

Онлайн-магазин на ASP.NET Core Minimal API.

## Стек
- .NET 10, Minimal API, EF Core (MS SQL), Dapper
- JWT (access + refresh с ротацией), Хеширование через SHA256
- Redis / memory cache
- FluentValidation, Serilog, Swagger
- Health-checks, rate limiting

## Запуск
1. SQL Server (локальный, Windows Auth)
2. `dotnet ef database update`
3. `dotnet run`
4. Swagger: `https://localhost:7XXX/swagger`

## Тестовые пользователи (seed)
- `admin` / `secret123` — Role: Admin
- `testuser` / `secret123` — Role: User

## Эндпоинты
- `POST /api/auth/register`, `/login`, `/refresh`, `/logout`
- `GET/POST/PUT/DELETE /api/categories`, `/api/products`
- `POST/GET/PATCH /api/orders`
- `GET /api/reports/sales` (admin, Dapper)
- `GET /health`

## Архитектура
Endpoints → Services → Data (EF Core) + Infrastructure (JWT, Cache, Middleware)
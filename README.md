# Nexus Store

Full-stack e-commerce app. ASP.NET Core 8 Web API on the back end, Angular on the front end. Customers browse products, fill a basket, pay with Stripe and track orders. Admins manage products and ship orders.

## Screenshots

![Shop page](screenshots/shop-page.png)

| Basket | Admin dashboard |
|---|---|
| ![Basket](screenshots/basket.png) | ![Admin dashboard](screenshots/admin-dashboard.png) |

## Features

- Product list with brands, categories, search, sorting and paging
- Basket stored in Redis
- Register and login with ASP.NET Core Identity and JWT
- Checkout with delivery methods, saved address and Stripe payments
- Order history and order details per user
- Admin area (role `Admin` only): add, edit and delete products, mark orders as shipped
- Redis response caching on product endpoints
- Global exception middleware with a consistent error response, Serilog logging to file
- Email sending (MailKit/SMTP) through an email service

## Tech stack

| Layer | Tools |
|---|---|
| API | .NET 8, ASP.NET Core Web API, Entity Framework Core, SQL Server, AutoMapper, Swagger |
| Architecture | Domain / Application / Infrastructure / API projects, generic repository + Unit of Work, specification pattern |
| Security | ASP.NET Core Identity, JWT bearer, role-based authorization |
| Cache and payments | Redis (StackExchange.Redis), Stripe |
| Front end | Angular (standalone components), RxJS, Bootstrap 5, ngx-bootstrap, ngx-toastr, Stripe.js |

## Project structure

```
Nexus.API              controllers, DTOs, middleware, Program.cs
Nexus.Application      application layer
Nexus.Domain           entities and interfaces
Nexus.Infrastructure   EF Core contexts, repositories, services (token, payment, email, photo, orders, cache), seed data
Nexus.Tests            test project
client                 Angular app
```

## API overview

| Area | Endpoints |
|---|---|
| Account | `POST /api/account/register`, `POST /api/account/login`, `GET/PUT /api/account/address`, `GET /api/account/auth` |
| Products | `GET /api/products`, `GET /api/products/{id}`, `GET /api/products/brands`, `GET /api/products/categories` |
| Basket | `GET /api/basket`, `POST /api/basket`, `DELETE /api/basket` |
| Orders | `POST /api/orders`, `GET /api/orders`, `GET /api/orders/{id}`, `GET /api/orders/deliveryMethods`, `PUT /api/orders/{id}/pay` |
| Payments | `POST /api/payments/{basketId}` |
| Admin | `POST/PUT/DELETE /api/admin/products`, `GET /api/admin/orders`, `PUT /api/admin/orders/{id}/ship` |

Swagger UI is available in Development at `/swagger`.

## Run it locally

Requirements: .NET 8 SDK, Node.js, SQL Server, Redis, a Stripe test account.

1. Clone the repo.
2. Create `Nexus.API/appsettings.json` (it is not committed). Do not commit real secrets. Use `dotnet user-secrets` or environment variables for the values:
   - `ConnectionStrings:DefaultConnection` and `ConnectionStrings:IdentityConnection` (SQL Server), `ConnectionStrings:Redis`
   - `Token:Key` and `Token:Issuer`
   - `StripeSettings:SecretKey`. The Stripe publishable key (test mode) is set in `client/src/app/checkout/checkout.ts`
   - `EmailSettings:SmtpServer`, `Port`, `SenderName`, `SenderEmail`, `Password` (only needed for email)
3. Apply the migrations: `dotnet ef database update --context StoreContext` and the same for the identity context (`AppIdentityDbContext`).
4. Start Redis on port 6379.
5. Run the API on the https profile, because the Angular client calls `https://localhost:7124`: `dotnet run --project Nexus.API --launch-profile https`. Run `dotnet dev-certs https --trust` once if the browser does not trust the certificate.
6. Run the client: `cd client && npm install && ng serve`, then open `http://localhost:4200`.

## What I built

My main full-stack project. I designed the layered structure, the JWT and role setup, the Stripe payment flow and the Redis caching, and wrote the Angular client.

## Author

Mohamed Magdy, .NET full-stack developer. github.com/Imagdy00

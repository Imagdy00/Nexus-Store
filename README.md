# Nexus E-Commerce Platform

A robust, production-ready Full-Stack E-commerce application developed using **.NET 8** and **Angular 18**. This platform integrates modern architectural patterns with secure payment solutions.

## ?? Key Features
- **Clean Architecture:** Separated business logic using Domain, Application, and Infrastructure layers.
- **Identity & Security:** Secure Authentication with JWT and Role-Based Authorization.
- **High Performance:** Implemented Redis Caching for products to reduce database load.
- **Modern UI:** Angular 18 with Standalone Components and Bootstrap 5 for a responsive design.
- **Payment Integration:** Stripe API integration to handle secure payments.
- **Admin Dashboard:** Full product management (CRUD) and Order status tracking.

## ??? Tech Stack
- **Back-end:** .NET 8, Entity Framework Core, SQL Server, Redis, Serilog.
- **Front-end:** Angular 18, RxJS, Bootstrap 5, ngx-bootstrap.
- **Security:** IdentityCore, JWT, Stripe API.

## ?? How to Run
1. **Clone the repository:**
   `git clone [your-repo-link]`
2. **Back-end:**
   - Open in Visual Studio.
   - Run Migrations: `Update-Database -Context StoreContext`.
   - Ensure Redis is running on port 6379.
   - Run the API on port 7124.
3. **Front-end:**
   - Navigate to the `client` folder.
   - Run `npm install`.
   - Run `ng serve`.

## ?? Project Screenshots

### Shop Page
![Shop Page](screenshots/shop-page.png)

### Admin Dashboard
![Admin Dashboard](screenshots/admin-dashboard.png)
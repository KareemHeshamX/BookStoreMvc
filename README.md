# 📚 BookStoreMvc Web Application

A complete, beginner-friendly Full-Stack ASP.NET Core MVC web application built for university project discussion and evaluation. It implements the classic Model-View-Controller architectural pattern with complete multi-role functionality.

---

## ✨ Features

- **User Accounts & Security**:
  - Secure registration and login with encrypted SHA-256 passwords.
  - Role-based authorization (`Admin` vs `User`).
  - Cookie-based authentication tracking user identity and claims.
- **Customer Experience**:
  - Fully responsive, rich card-based design with dynamic stock indicators.
  - Live client-side instant search and filtering by category.
  - Dedicated book details showcase.
- **Shopping Cart & Checkout**:
  - Real-time cart state management (add items, increment/decrement quantity).
  - Automatic removal when item quantities reach zero.
  - Order checkout that securely updates backend inventory quantities.
- **Admin Management Dashboard**:
  - Full CRUD operations for Store inventory (Create, Read, Update, Delete books).
  - Input forms utilizing strongly typed Data Annotation validation rules.

---

## 🛠️ Technology Stack

- **Frontend**: HTML5, Vanilla CSS (Modern Grid/Flexbox styling), Vanilla JavaScript, Bootstrap Icons.
- **Backend**: ASP.NET Core MVC (C#), Razor View Engine (`.cshtml`).
- **Database**: Microsoft SQL Server accessed via Entity Framework Core (Code-First Approach).

---

## 📁 Project Structure

```text
BookStoreMvc/
├── Controllers/       # Orchestrators handling route requests & logic
├── Models/            # Domain database entities & business rules
├── ViewModels/        # Specialized DTO classes mapped to UI forms
├── Views/             # Server-rendered Razor HTML/CSS templates
├── wwwroot/           # Public static assets (CSS, images, JS scripts)
└── Program.cs         # Application entry point & Dependency Injection setup
```

---

## 🚀 Getting Started & Local Setup

### 1. Prerequisites
- **Visual Studio Community** (with the *ASP.NET and web development* workload).
- **Microsoft SQL Server** (running locally via SSMS).

### 2. Database Connection
Verify the connection string inside `appsettings.json` points to your local SQL Server instance:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.;Database=BookStoreMvcDb;Trusted_Connection=True;TrustServerCertificate=True"
}
```

### 3. Entity Framework Migrations
Open the **Package Manager Console (PMC)** inside Visual Studio and run:
```powershell
Add-Migration InitialCreate
Update-Database
```
*This command automatically generates the SQL tables and seeds pre-configured sample books.*

---

## 🔐 Admin Account Setup

To protect administrative access, regular registration only creates standard `User` accounts. To create an administrator, run the following SQL script directly inside SQL Server Management Studio (SSMS):

```sql
INSERT INTO Users (FullName, Email, PasswordHash, Role)
VALUES (
    'Main Admin',
    'admin@bookstore.com',
    LOWER(CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'Admin@123'), 2)),
    'Admin'
);
```

### Admin Credentials:
- **Email**: `admin@bookstore.com`
- **Password**: `Admin@123`

---

## 💡 Notes for Evaluation / Discussion
- **Dependency Injection**: Services and database contexts are scoped securely per HTTP request to ensure clean multi-user threading.
- **Deferred Execution**: Backend queries use `IQueryable` structures to optimize database server load.
- **ViewModel Isolation**: Critical user input flows use isolated ViewModels to prevent over-posting vulnerabilities.
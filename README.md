# 🎓 StudentWeb

**StudentWeb** is a student-oriented web application designed to help students organize their academic activities, manage personal tasks, share information, and stay up to date with university events.

The application was developed as part of the **ASP.NET Advanced course at SoftUni**, with a focus on ASP.NET Core MVC, clean architecture, service-layer separation, authentication, and unit testing.

---

## 📋 Table of Contents

- [About the Project](#-about-the-project)
- [Technologies Used](#-technologies-used)
- [Prerequisites](#-prerequisites)
- [Getting Started](#-getting-started)
- [Project Structure](#-project-structure)
- [Features](#-features)
- [Usage](#-usage)
- [Database Setup](#-database-setup)
- [Configuration](#-configuration)
- [Testing](#-testing)
- [Contributing](#-contributing)
- [License](#-license)
- [Contact](#-contact)

---

## 📖 About the Project

StudentWeb provides students with a centralized platform for managing their academic activities and accessing useful educational information.

The application allows users to:

- Manage personal tasks and track their progress.
- Browse upcoming university events.
- Create, edit, and share blog posts.
- Access educational materials.

The project follows the **ASP.NET Core MVC architecture** and uses **Entity Framework Core** for database operations.

It demonstrates practical implementation of several advanced ASP.NET Core concepts, including:

- Service-layer architecture and separation of concerns.
- Dependency Injection.
- Authentication and Authorization.
- Entity Framework Core Code-First approach.
- Server-side data validation.
- Unit testing of business logic.

---

## 🛠️ Technologies Used

| Technology | Version | Purpose |
|---|---|---|
| C# | - | Main programming language |
| ASP.NET Core MVC | 8.0 | Web application framework |
| Entity Framework Core | 8.0 | Object-relational mapping |
| Microsoft SQL Server | - | Relational database |
| ASP.NET Core Identity | 8.0 | Authentication and user management |
| Bootstrap | 5.3 | Responsive frontend styling |
| Razor Views | - | Server-side HTML rendering |
| LINQ | - | Data querying |
| NUnit | - | Unit testing |
| EF Core InMemory | 8.0 | Isolated database testing |
| Git & GitHub | - | Version control |

---

## ✅ Prerequisites

Before running the project, make sure you have installed:

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or Visual Studio Code
- Microsoft SQL Server
- [SQL Server Management Studio (SSMS)](https://learn.microsoft.com/en-us/ssms/install/install)
- Git

---

## 🚀 Getting Started

Follow these steps to run StudentWeb locally.

### 1. Clone the repository

```bash
git clone https://github.com/er1k06/StudentWeb.git
cd StudentWeb
```

### 2. Restore dependencies

```bash
dotnet restore
```

### 3. Configure the database connection

Update the `SqlServerDev` connection string in `appsettings.json` or `appsettings.Development.json` to match your local SQL Server configuration.

### 4. Apply database migrations

```bash
dotnet ef database update
```

If the EF Core CLI tool is not installed, install it using:

```bash
dotnet tool install --global dotnet-ef
```

### 5. Run the application

```bash
dotnet run
```

Open the HTTPS URL displayed in the terminal to access StudentWeb.

---

## 📁 Project Structure

The solution follows a layered structure to separate application responsibilities.

```text
StudentWeb/
│
├── StudentWeb/
│   │
│   ├── Controllers/             # MVC controllers
│   │
│   ├── Data/
│   │   ├── Models/              # Database entities
│   │   ├── Enums/               # Application enumerations
│   │   ├── Response/            # Shared service responses
│   │   └── StudentWebDbContext.cs
│   │
│   ├── Services/
│   │   ├── Interfaces/          # Service contracts
│   │   └── ...                  # Business logic
│   │
│   ├── ViewModels/              # View-specific models
│   │
│   ├── Views/                   # Razor views
│   │
│   ├── wwwroot/                 # CSS, JavaScript and images
│   │
│   ├── Migrations/              # EF Core migrations
│   │
│   ├── appsettings.json         # Application configuration
│   └── Program.cs               # Application entry point
│
├── StudentWeb.Tests/            # Unit test project
│
└── README.md
```

---

## ✨ Features

### 👤 User Management

- User registration and login using ASP.NET Core Identity.
- Authenticated access to protected application features.
- Role-based authorization support.

### 📋 Task Management

- Create personal tasks.
- Edit existing tasks.
- Delete tasks.
- Track task progress and completion status.
- Associate tasks with individual user accounts.

### 📅 Events

- Browse upcoming university events.
- View detailed event information.
- Create, edit, and delete events.
- Upload event images.
- Paginated event listings.

### 📝 Blog

- Browse blog posts and messages.
- Share information with other students.
- Read content published by other users.

### 📚 Educational Materials

- Dedicated section for educational materials.
- Centralized access to useful learning resources.

### 🏗️ Architecture & Security

- ASP.NET Core MVC architecture.
- Service and Interface pattern.
- Dependency Injection.
- Entity Framework Core Code-First approach.
- Server-side validation.
- Anti-forgery protection for form submissions.
- User-specific data access and authorization.

---

## 💻 Usage

After launching the application:

1. Register a new account or log in.
2. Navigate through the main navigation menu.
3. Open the **Tasks** section to manage personal tasks.
4. Visit **Events** to browse upcoming university events.
5. Explore the **Blog** section to read and share information.
6. Visit **Materials** to access educational resources.

Some functionality may require an authenticated account.

---

## 🗄️ Database Setup

StudentWeb uses **Entity Framework Core** with a **Code-First approach** and Microsoft SQL Server.

The database schema is managed through Entity Framework Core migrations.

To apply all existing migrations, run:

```bash
dotnet ef database update
```

The application uses a configured SQL Server connection string.

Initial application data, including events, can be populated through database seeding.

---

## ⚙️ Configuration

The database connection is configured in `appsettings.json`.

Example configuration:

```json
{
  "ConnectionStrings": {
    "SqlServerDev": "YOUR_SQL_SERVER_CONNECTION_STRING"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

**Important:** Never commit passwords, API keys, or other sensitive configuration values to source control.

For local development, consider using:

- .NET User Secrets.
- Environment variables.

---

## 🧪 Testing

The solution includes a separate `StudentWeb.Tests` project for unit testing.

The testing setup uses:

- **NUnit** – testing framework.
- **Entity Framework Core InMemory** – isolated database contexts.
- **Service-layer testing** – testing business logic independently from the web application.

The goal is to achieve at least **65% business logic test coverage**, as required by the course assignment.

To execute the tests, run:

```bash
dotnet test
```

---

## 🤝 Contributing

StudentWeb was developed as an individual educational project.

Suggestions, feedback, and improvement ideas are welcome.

---

## 📄 License

This project is intended for educational purposes and was developed as part of the **ASP.NET Advanced course at SoftUni**.

---

## 📬 Contact

**GitHub:** [@er1k06](https://github.com/er1k06)

**Repository:** [StudentWeb](https://github.com/er1k06/StudentWeb)

Developed as part of the ASP.NET Advanced course at SoftUni.

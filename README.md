🎓 StudentWeb

A student-oriented web application designed to help students organize their academic activities, manage tasks, share information, and stay up to date with university events.







📋 Table of Contents

About the Project

Technologies Used

Prerequisites

Getting Started

Project Structure

Features

Usage

Database Setup

Configuration

Testing

Contributing

License

Contact

📖 About the Project

StudentWeb is a web application developed as part of the ASP.NET Advanced course at SoftUni.

The main purpose of the application is to provide students with a centralized platform where they can organize their academic activities and access useful information.

Students can manage personal tasks, explore upcoming university events, publish and read blog posts, and access educational materials. The application follows the ASP.NET Core MVC architecture and uses Entity Framework Core for database operations.

The project focuses on applying advanced ASP.NET Core concepts, including service-layer architecture, dependency injection, authentication, authorization, data validation, and unit testing.

🛠️ Technologies Used

Technology

Version

Purpose

C#

-

Main programming language

ASP.NET Core MVC

8.0

Web application framework

Entity Framework Core

8.0

ORM / Database access

SQL Server

-

Relational database

ASP.NET Core Identity

8.0

Authentication and user management

Bootstrap

5.3

Responsive frontend styling

Razor Views

-

Server-side HTML rendering

LINQ

-

Data querying

NUnit

-

Unit testing

Git & GitHub

-

Version control

✅ Prerequisites

Make sure you have the following installed before running the project:

.NET SDK 8.0

Visual Studio 2022 or VS Code

SQL Server

SQL Server Management Studio

Git

🚀 Getting Started

Follow these steps to get the project running locally.

1. Clone the repository

git clone https://github.com/er1k06/StudentWeb.git
cd StudentWeb

2. Restore dependencies

dotnet restore

3. Configure the database connection

Update the connection string in appsettings.json or appsettings.Development.json according to your local SQL Server configuration.

4. Apply database migrations

dotnet ef database update

5. Run the application

dotnet run

Open the HTTPS URL displayed in the terminal to access StudentWeb.

📁 Project Structure

StudentWeb/
│
├── StudentWeb/
│   ├── Controllers/           # MVC Controllers
│   ├── Data/
│   │   ├── Models/            # Database entities
│   │   ├── Enums/             # Application enums
│   │   ├── Response/          # Shared service responses
│   │   └── StudentWebDbContext.cs
│   │
│   ├── Services/
│   │   ├── Interfaces/        # Service contracts
│   │   └── ...                # Business logic
│   │
│   ├── ViewModels/            # View-specific models
│   ├── Views/                 # Razor Views
│   ├── wwwroot/               # CSS, JavaScript and images
│   ├── Migrations/            # EF Core migrations
│   ├── appsettings.json       # Application configuration
│   └── Program.cs             # Application entry point
│
├── StudentWeb.Tests/          # Unit test project
│
└── README.md

✨ Features

User Management

User registration and login using ASP.NET Core Identity.

Authenticated access to protected application features.

Role-based authorization support.

Task Management

Create personal tasks.

Edit existing tasks.

Delete tasks.

Track task progress and completion status.

Tasks are associated with individual users.

Events

Browse upcoming university events.

View detailed event information.

Create, edit, and delete events.

Upload event images.

Paginated event listing.

Blog

Browse blog posts and messages.

Share information with other students.

Educational Materials

Dedicated section for educational materials.

Designed to provide students with access to useful learning resources.

Architecture and Security

ASP.NET Core MVC architecture.

Service and Interface pattern.

Dependency Injection.

Entity Framework Core Code-First approach.

Server-side validation.

Anti-forgery protection for form submissions.

User-specific data access.

💻 Usage

After launching the application:

Register a new account or log in.

Navigate through the main navigation menu.

Open the Tasks section to manage personal tasks.

Visit Events to browse upcoming events.

Explore the Blog section to read and share information.

Visit Materials to access educational resources.

Some functionality may require an authenticated account.

🗄️ Database Setup

StudentWeb uses Entity Framework Core with a Code-First approach and Microsoft SQL Server.

The database schema is managed through EF Core migrations.

To apply existing migrations:

dotnet ef database update

The application uses a configured SQL Server connection string.

Initial application data, including events, can be populated through database seeding.

⚙️ Configuration

The database connection is configured in appsettings.json.

Example:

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

Important: Never commit passwords, API keys, or other sensitive configuration values to source control. Use user secrets or environment variables for local development.

🧪 Testing

The solution includes a separate StudentWeb.Tests project for unit testing.

The testing setup uses:

NUnit

Entity Framework Core InMemory

Isolated database contexts for tests

The goal is to test service-layer business logic independently from the web application and achieve at least 65% business logic test coverage, as required by the course assignment.

Run the tests using:

dotnet test

🤝 Contributing

This project was developed as an individual educational project.

Suggestions and feedback are welcome.

📄 License

This project is intended for educational purposes as part of the SoftUni ASP.NET Advanced course.

📬 Contact

GitHub: er1k06

Project Repository: StudentWeb

Developed as part of the ASP.NET Advanced course at SoftUni.

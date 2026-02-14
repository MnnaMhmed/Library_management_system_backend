# Library Management System

## Overview

The Library Management System is a full-stack web application developed to manage books, users, and library operations efficiently.  

The system provides secure authentication using JWT and implements role-based authorization to control access to system features.

This project demonstrates practical implementation of Clean Architecture using ASP.NET Core and Angular.

---

## Tech Stack

### Frontend
- Angular
- TypeScript
- HTML5
- CSS3
- Angular Material

### Backend
- ASP.NET Core Web API
- Entity Framework Core
- RESTful API Design

### Database
- SQL Server

### Authentication & Authorization
- JWT (JSON Web Tokens)
- Role-Based Access Control

### Architecture & Design Principles
- Clean Architecture
- SOLID Principles
- Layered Architecture
- Separation of Concerns

---

## System Roles

### Admin
- Manage users
- Manage books
- Full system access

### Librarian
- Manage books
- View system data

### User
- View available books

---

## Features

- Secure user authentication
- JWT-based authorization
- Role-based access control
- CRUD operations for books
- Form validation
- Global error handling
- Clean separation between business logic and data access
- RESTful API integration with Angular frontend
- Responsive user interface

---

## Backend Architecture

The backend follows Clean Architecture principles and is divided into four main layers:

### 1. Domain Layer
- Core business entities
- Business rules
- No external dependencies

### 2. Application Layer
- Business logic
- Service interfaces
- DTOs
- Use cases

### 3. Infrastructure Layer
- Entity Framework Core
- Database context
- Repository implementations
- External service integrations

### 4. API Layer
- Controllers
- Dependency Injection configuration
- Authentication and middleware setup

Dependency flow direction:

API → Application → Domain  
Infrastructure → Application  

The Domain layer does not depend on any external layer.

---

## Project Structure

library-management-system
│
├── backend
│ ├── Library.Api
│ ├── Library.Application
│ ├── Library.Domain
│ ├── Library.Infrastructure
│ └── Library System.sln
│
├── frontend
│ └── Angular Application
│
└── images

---

## API Sample Endpoints

### Authentication
- POST /api/auth/register
- POST /api/auth/login

### Books
- GET /api/books
- GET /api/books/{id}
- POST /api/books
- PUT /api/books/{id}
- DELETE /api/books/{id}

---

## How to Run the Project

### Backend

1. Open the solution file in Visual Studio.
2. Update the connection string inside `appsettings.json`.
3. Open Package Manager Console.
4. Run:

   Update-Database

5. Start the API project.
6. The API will run on the configured localhost port.

### Frontend

1. Navigate to the frontend directory.
2. Install dependencies:

   npm install

3. Run the Angular development server:

   ng serve

4. Open your browser and navigate to:

   http://localhost:4200

---

## Database Configuration

Update the connection string in `appsettings.json`:

"ConnectionStrings": {
  "DefaultConnection": "Your_Connection_String_Here"
}

Ensure SQL Server is running before starting the backend.

---

## Technical Highlights

- Implementation of JWT authentication with claims
- Role-based authorization
- Clean Architecture with strict layer separation
- Repository pattern with Entity Framework Core
- Dependency Injection configuration
- Structured and maintainable folder organization
- LINQ-based optimized queries

---

## Possible Improvements

- Add pagination for book listing
- Add search and filtering functionality
- Add unit testing
- Deploy the application to cloud hosting

---

## Author

Menna Mohammed  
Full Stack Developer  
Angular and ASP.NET Core

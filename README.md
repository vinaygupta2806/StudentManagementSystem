# Student Management System

A full-stack Student Management System built using **ASP.NET Core 9 Web API**, **Angular**, and **SQL Server**.

---

## Features

### Backend
- CRUD Operations
- JWT Authentication
- SQL Server with Entity Framework Core
- Repository Pattern
- Service Layer
- Global Exception Middleware
- Serilog Logging
- Swagger API Documentation
- Layered Architecture

### Frontend
- Angular UI
- Student Listing
- Add Student
- Update Student
- Delete Student
- HTTP Client Integration
- JWT Authentication Support
- Responsive UI
---

## Technologies

### Backend
- .NET 9
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- JWT Authentication
- Serilog
- Swagger

### Frontend
- Angular
- TypeScript
- HTML5
- CSS3
- RxJS
- Angular HttpClient

---

# Project Structure

```text
StudentManagementSystem
│
├── Backend
│
└── Frontend
```

---

# Backend Setup

## Clone Repository

```bash
git clone https://github.com/vinaygupta2806/StudentManagementSystem.git
```

---

## Restore Packages

```bash
dotnet restore
```

---

## Update Connection String

Update `appsettings.json`

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.;Database=StudentDB;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

---

## Create Database

```bash
dotnet ef migrations add InitialCreate

dotnet ef database update
```

---

## Run Backend

```bash
dotnet run
```

Backend URL

```
https://localhost:7100
```

Swagger

```
https://localhost:7100/swagger
```

---

# Frontend Setup

Navigate to Angular project

```bash
cd student-management-ui
```

Install packages

```bash
npm install
```

Run Angular

```bash
ng serve
```

Frontend URL

```
http://localhost:4200
```

---

# Configure Angular API URL

Open

```
src/app/environment.ts
```

Update

```typescript
export const environment = {
    production: false,
    apiUrl: 'https://localhost:7100/api/Student'
};
```

---

# Authentication

Login Endpoint

```
POST /api/Auth/login
```

Request

```json
{
  "username": "admin",
  "password": "admin123"
}
```

Response

```json
{
  "token": "JWT_TOKEN"
}
```

Copy the JWT token and authorize in Swagger, or configure the Angular application to store the token (for example, in `localStorage`) and attach it to API requests using an HTTP interceptor.

---

# Student APIs

| Method | Endpoint |
|----------|---------------------------------------------|
| GET | `/api/Student/getAllStudents` |
| GET | `/api/Student/getStudentById?id={id}` |
| GET | `/api/Student/getStudentByName?name={name}` |
| POST | `/api/Student/addStudent` |
| PUT | `/api/Student/updateStudent` |
| DELETE | `/api/Student/deleteStudent?id={id}` |

---

# Screenshots

## Swagger

![alt text](image.png)

![alt text](image-1.png)

## Angular Dashboard

![alt text](image-2.png)

---

# Future Enhancements

- Unit Testing using xUnit and Moq
- Docker Support
- Role-Based Authorization
- Pagination and Search
- Refresh Token Authentication
- CI/CD Pipeline

---

# Author

**Vinay Gupta*

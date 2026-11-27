# Experiment 10 - Student Management REST API (ASP.NET Core)

Student Management REST API built with ASP.NET Core Web API (.NET 8).

Student: Hamid Hussain (92400103509), B.Tech Computer Engineering, Sem V,
Marwadi University. Subject: .NET Technologies (01CE1523).

## Features
- Full CRUD REST API: GET /api/students, GET /api/students/{id},
  POST /api/students, PUT /api/students/{id}, DELETE /api/students/{id}
- Student model with Data Annotation validation
- Custom RequestLoggingMiddleware (logs method + path + status code)
- Global ExceptionHandlingMiddleware (JSON error responses)
- Swagger UI in Development

## Run
```bash
dotnet run --project StudentApi -c Release --urls http://localhost:5020
```
Then open http://localhost:5020/swagger

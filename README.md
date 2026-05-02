\# Simple Todo API



RESTful API for managing todo items, demonstrating .NET Web API patterns, dependency injection, and unit testing.



\## Features

\- ✅ Full CRUD operations for todo items

\- ✅ RESTful API design with proper HTTP status codes

\- ✅ Swagger/OpenAPI documentation

\- ✅ Dependency injection pattern

\- ✅ Unit tests with xUnit (7 test cases, 100% service coverage)

\- ✅ In-memory data storage



\## Tech Stack

\- .NET 10 Web API

\- xUnit testing framework

\- Swagger/OpenAPI for API documentation

\- Dependency Injection (built-in .NET DI container)



\## Running Locally



\### Prerequisites

\- .NET 10 SDK



\### Steps

```bash

\# Restore dependencies

dotnet restore



\# Run the API

dotnet run



\# Navigate to Swagger UI

\# https://localhost:5183/swagger

```



\### Running Tests

```bash

dotnet test

```



\*\*Expected output:\*\*

## API Endpoints

| Method | Endpoint | Description | Response |
|--------|----------|-------------|----------|
| GET | `/api/todo` | Get all todos | `200 OK` |
| GET | `/api/todo/{id}` | Get todo by ID | `200 OK` or `404` |
| POST | `/api/todo` | Create new todo | `201 Created` |
| PUT | `/api/todo/{id}` | Update todo | `204 No Content` or `404` |
| DELETE | `/api/todo/{id}` | Delete todo | `204 No Content` or `404` |

## Example Request

**POST** `/api/todo`
```json
{
  "title": "Complete project documentation",
  "description": "Write README and API docs",
  "isCompleted": false
}
```

**Response:** `201 Created`
```json
{
  "id": 1,
  "title": "Complete project documentation",
  "description": "Write README and API docs",
  "isCompleted": false,
  "createdAt": "2026-05-03T07:30:00Z"
}
```

## Project Structure

SimpleTodoApi/
├── Controllers/       # API endpoints
├── Services/          # Business logic layer
├── Models/            # Data models
└── Program.cs         # App configuration

SimpleTodoApi.tests/   # Unit tests

## Author
Bharadwaj Ganti  
Backend .NET Developer  
[LinkedIn](https://linkedin.com/in/bharadwaj-ganti-040431122) | [GitHub](https://github.com/BharadwajGanti-creator)


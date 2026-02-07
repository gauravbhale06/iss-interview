# Solution Documentation

## Problems Identified

The initial implementation mixed responsibilities across layers. Controllers contained business logic, state was managed in memory without clear ownership, and services had no abstraction. Validation was minimal, error handling inconsistent, and tests covered only happy paths without asserting real behavior. This made the code harder to maintain, extend, and test.

## Architectural Decisions

A simple layered architecture was applied. Controllers were limited to HTTP concerns, while business logic was moved into a dedicated service layer. Service interfaces were introduced to decouple controllers from implementations and improve testability. Dependency injection is used consistently, and API responses now follow predictable REST conventions.

## Trade-offs

Persistence was kept in memory to avoid introducing database complexity. The focus was on correctness, structure, and testability rather than infrastructure. Advanced patterns and frameworks were intentionally avoided to keep the solution straightforward.

## How to Run

### Prerequisites
- .NET SDK (same version as provided in the project)

### Build
```bash
dotnet build
```

### Run
```bash
dotnet run --project TodoApi
```

### Test
```bash
dotnet test
```

## API Documentation

### Create TODO
POST /api/todo

Request Body:
```json
{
  "title": "Sample task"
}
```

### Get TODOs
GET /api/todo

### Update TODO
PUT /api/todo/{id}

Request Body:
```json
{
  "title": "Updated task",
  "isCompleted": true
}
```

### Delete TODO
DELETE /api/todo/{id}

## Future Improvements

Introduce persistent storage, add DTOs and mapping, implement global exception handling, add pagination, and expand integration test coverage.

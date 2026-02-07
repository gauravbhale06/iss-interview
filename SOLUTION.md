# Solution Documentation

## Problems Identified
The original implementation mixed responsibilities between controllers and services, relied on in-memory static state, lacked validation, and had minimal test coverage. This made the code hard to maintain and difficult to test.

## Architectural Decisions
A simple layered architecture was introduced. Controllers now handle HTTP concerns only, while business logic lives in a service layer behind an interface. Dependency injection is used to decouple components and improve testability.

## How to Run
dotnet build  
dotnet run --project TodoApi  
dotnet test  

## API Documentation
POST /api/todo  
GET /api/todo  
PUT /api/todo/{id}  
DELETE /api/todo/{id}  

## Future Improvements
Add persistent storage, introduce DTOs, implement global exception handling, and add integration tests.

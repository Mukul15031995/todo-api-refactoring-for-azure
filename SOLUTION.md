# Solution Documentation

**Candidate Name:** Mukul M. Londhe
**Completion Date:** o7/o7/2026
---

## Problems Identified

_Describe the issues you found in the original implementation. Consider aspects like:_
- Architecture and design patterns
- Code quality and maintainability
- Security vulnerabilities
- Performance concerns
- Testing gaps

- Business logic and data access were tightly coupled.
- No Repository pattern or proper layered architecture.
- Dependency Injection was not fully utilized.
- Limited unit test coverage.
- Code was difficult to maintain and extend.
- Exception handling and validation could be improved.

---

## Architectural Decisions

_Explain the architecture you chose and why. Consider:_
- Design patterns applied
- Project structure changes
- Technology choices
- Separation of concerns


- Implemented Repository Pattern to separate data access.
- Added a Service layer for business logic.
- Used Dependency Injection for loose coupling.
- Used DTOs for Create and Update operations.
- Added unit tests using xUnit and Moq.

---

## Trade-offs

_Discuss compromises you made and the reasoning behind them. Consider:_
- What did you prioritize?
- What did you defer or simplify?
- What alternatives did you consider?


Prioritized:
- Clean architecture
- Maintainability
- Unit testing
- Separation of concerns

Deferred:
- FluentValidation
- Serilog
- AutoMapper
- Authentication
- Integration tests
- Docker support

---

## How to Run

### Prerequisites
- .NET 8 SDK

### Build
```bash
dotnet restore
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

---

## API Documentation

### Endpoints

#### Create TODO
```
Method: POST
URL: /api/todo

Request Body:
{
  "title": "Complete Assignment",
  "description": "Finish the TODO API",
  "isCompleted": false
}

Response:
201 Created
{
  "id": 1,
  "title": "Complete Assignment",
  "description": "Finish the TODO API",
  "isCompleted": false,
  "createdAt": "2026-07-07T10:00:00Z"
}
```

#### Get TODO(s)
```
Method: GET
URL: /api/todo

Response:
200 OK
[
  {
    "id": 1,
    "title": "Complete Assignment",
    "description": "Finish the TODO API",
    "isCompleted": false,
    "createdAt": "2026-07-07T10:00:00Z"
  }
]
```

#### Update TODO
```
Method: PUT
URL: /api/todo/{id}

Request Body:
{
  "title": "Updated Assignment",
  "description": "Updated Description",
  "isCompleted": true
}

Response:
204 No Content
```

#### Delete TODO
```
Method: DELETE
URL: /api/todo/{id}

Response:
204 No Content
```
```

---

## Future Improvements

_What would you do if you had more time? Consider:_
- Additional features
- Performance optimizations
- Enhanced testing
- Better documentation
- Deployment considerations


- Add AutoMapper
- Add JWT Authentication
- Add Integration Tests
- Add Docker support
- Add CI/CD pipeline

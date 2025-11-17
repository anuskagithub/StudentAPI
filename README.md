### Student Management API (CQRS + Mediator + In-Memory Storage)

A simple ASP.NET Core Web API implementing CQRS, a custom Mediator pattern, and in-memory data storage to manage student records.
This project supports:

✔ Add Student
✔ Update Student
✔ Delete Student
✔ Get All Students

Everything is implemented without a database, using in-memory lists for simplicity.

## Concepts Used
✅ CQRS (Command Query Responsibility Segregation)
- Commands modify data → Add, Update, Delete
- Queries read data → GetAll

✅ Mediator Pattern
- A custom IMediator routes commands & queries to their appropriate handlers.

✅ In-Memory Storage
- No database required.
- InMemoryStudentRepository stores students using a List<Student>.

## How to run

1. Open the solution `StudentAPI.sln` in Visual Studio.
2. Build: `Build -> Rebuild Solution`.
3. Run (F5) — Visual Studio will open a browser with the correct `https://localhost:<port>/swagger` URL.
4. Open Swagger UI at `https://localhost:<port>/swagger` and test:
   - `GET /api/Students`
   - `POST /api/Students`
   - `PUT /api/Students/{id}`
   - `DELETE /api/Students/{id}`

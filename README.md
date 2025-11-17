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

## How to Run the Project
- 1. Open the solution in Visual Studio

File → Open → Project/Solution → StudentAPI.sln

- 2. Build the Project
Build → Rebuild Solution

- 3. Run 
Press F5 or Ctrl + F5

- 4. Open Swagger UI
Use the URL from the debug console (example):
https://localhost:7181/swagger

Swagger will display all API endpoints.

API Endpoints
GET /api/Students

Retrieve all students.

Response Example:
[
  {
    "id": "b1cbb1ad-62b5-4ed1-bc48-bcebf06ddf3f",
    "firstName": "Alice",
    "lastName": "Brown",
    "age": 20
  }
]

POST /api/Students

Add a new student.

Request Body:
{
  "firstName": "John",
  "lastName": "Doe",
  "age": 21
}

Response:

Returns the created student with assigned Id.

PUT /api/Students/{id}

Update an existing student.

Request Body:
{
  "firstName": "UpdatedName",
  "lastName": "UpdatedLast",
  "age": 22
}

DELETE /api/Students/{id}

Delete a student by ID.

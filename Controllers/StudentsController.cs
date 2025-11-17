using Microsoft.AspNetCore.Mvc;
using StudentAPI.CQRS;
using StudentAPI.CQRS.Commands;
using StudentAPI.CQRS.Queries;
using StudentAPI.Models;

namespace StudentAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly IMediator _mediator;

    public StudentsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public IActionResult Get()
    {
        var students = _mediator.Send<GetAllStudentsQuery, IEnumerable<Student>>(new GetAllStudentsQuery());
        return Ok(students);
    }

    [HttpPost]
    public IActionResult Add(AddStudentDto dto)
    {
        var student = _mediator.Send<AddStudentCommand, Student>(
            new AddStudentCommand(dto.FirstName, dto.LastName, dto.Age)
        );

        return Ok(student);
    }

    [HttpPut("{id}")]
    public IActionResult Update(Guid id, UpdateStudentDto dto)
    {
        var result = _mediator.Send<UpdateStudentCommand, bool>(
            new UpdateStudentCommand(id, dto.FirstName, dto.LastName, dto.Age)
        );

        if (!result) return NotFound();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(Guid id)
    {
        var result = _mediator.Send<DeleteStudentCommand, bool>(
            new DeleteStudentCommand(id)
        );

        if (!result) return NotFound();
        return NoContent();
    }

}

public record AddStudentDto(string FirstName, string LastName, int Age);
public record UpdateStudentDto(string FirstName, string LastName, int Age);

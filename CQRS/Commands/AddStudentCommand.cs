using StudentAPI.CQRS;
using StudentAPI.Models;
using StudentAPI.Repositories;

namespace StudentAPI.CQRS.Commands;

public record AddStudentCommand(string FirstName, string LastName, int Age)
    : ICommand<Student>;

public class AddStudentCommandHandler : ICommandHandler<AddStudentCommand, Student>
{
    private readonly IStudentRepository _repo;

    public AddStudentCommandHandler(IStudentRepository repo)
    {
        _repo = repo;
    }

    public Student Handle(AddStudentCommand command)
    {
        var student = new Student
        {
            Id = Guid.NewGuid(),
            FirstName = command.FirstName,
            LastName = command.LastName,
            Age = command.Age
        };

        return _repo.Add(student);
    }
}

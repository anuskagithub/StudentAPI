using StudentAPI.Models;
using StudentAPI.Repositories;
using StudentAPI.CQRS;

namespace StudentAPI.CQRS.Commands;

public record UpdateStudentCommand(Guid Id, string FirstName, string LastName, int Age)
    : ICommand<bool>;

public class UpdateStudentCommandHandler : ICommandHandler<UpdateStudentCommand, bool>
{
    private readonly IStudentRepository _repo;

    public UpdateStudentCommandHandler(IStudentRepository repo)
    {
        _repo = repo;
    }

    public bool Handle(UpdateStudentCommand command)
    {
        var student = new Student
        {
            Id = command.Id,
            FirstName = command.FirstName,
            LastName = command.LastName,
            Age = command.Age
        };

        return _repo.Update(student);
    }
}

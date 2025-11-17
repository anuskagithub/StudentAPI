using StudentAPI.Repositories;
using StudentAPI.CQRS;

namespace StudentAPI.CQRS.Commands;

public record DeleteStudentCommand(Guid Id) : ICommand<bool>;

public class DeleteStudentCommandHandler : ICommandHandler<DeleteStudentCommand, bool>
{
    private readonly IStudentRepository _repo;

    public DeleteStudentCommandHandler(IStudentRepository repo)
    {
        _repo = repo;
    }

    public bool Handle(DeleteStudentCommand command)
    {
        return _repo.Delete(command.Id);
    }
}

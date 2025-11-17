using StudentAPI.Models;
using StudentAPI.Repositories;

namespace StudentAPI.CQRS.Queries;

public record GetAllStudentsQuery() : IQuery<IEnumerable<Student>>;

public class GetAllStudentsQueryHandler
    : IQueryHandler<GetAllStudentsQuery, IEnumerable<Student>>
{
    private readonly IStudentRepository _repo;

    public GetAllStudentsQueryHandler(IStudentRepository repo)
    {
        _repo = repo;
    }

    public IEnumerable<Student> Handle(GetAllStudentsQuery query)
    {
        return _repo.GetAll();
    }
}

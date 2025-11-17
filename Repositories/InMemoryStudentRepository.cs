using StudentAPI.Models;

namespace StudentAPI.Repositories;

public interface IStudentRepository
{
    IEnumerable<Student> GetAll();
    Student Add(Student student);
    bool Update(Student student);
    bool Delete(Guid id);
}

public class InMemoryStudentRepository : IStudentRepository
{
    private readonly List<Student> _students = new();

    public InMemoryStudentRepository()
    {
        _students.Add(new Student { Id = Guid.NewGuid(), FirstName = "Alice", LastName = "Brown", Age = 20 });
        _students.Add(new Student { Id = Guid.NewGuid(), FirstName = "Bob", LastName = "Smith", Age = 22 });
    }

    public IEnumerable<Student> GetAll() => _students;

    public Student Add(Student student)
    {
        _students.Add(student);
        return student;
    }

    public bool Update(Student student)
    {
        var index = _students.FindIndex(s => s.Id == student.Id);
        if (index == -1) return false;
        _students[index] = student;
        return true;
    }

    public bool Delete(Guid id)
    {
        var index = _students.FindIndex(s => s.Id == id);
        if (index == -1) return false;
        _students.RemoveAt(index);
        return true;
    }
}

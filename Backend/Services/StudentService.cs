using StudentManagementSystem.IRepositories;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Services;

public class StudentService : IStudentService
{
    private readonly IStudentRepository _studentRepository;

    public StudentService(IStudentRepository studentRepository)
    {
        _studentRepository = studentRepository;
    }

    public async Task<IReadOnlyList<StudentModel>> GetAllStudents()
    {
        return await _studentRepository.GetAllStudents();
    }
    public async Task<StudentModel> GetStudentById(int id)
    {
        return await _studentRepository.GetStudentById(id);
    }
    public async Task<StudentModel> GetStudentByName(string name)
    {
        return await _studentRepository.GetStudentByName(name);
    }

    public async Task<string> AddStudent(StudentModel model)
    {
        return await _studentRepository.AddStudent(model);
    }

    public async Task<string> UpdateStudent(StudentModel model)
    {
        return await _studentRepository.UpdateStudent(model);
    }

    public async Task<string> DeleteStudent(int id)
    {
        return await _studentRepository.DeleteStudent(id);
    }
}
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Services;

public interface IStudentService
{
    Task<IReadOnlyList<StudentModel>> GetAllStudents();
    Task<StudentModel> GetStudentById(int id);
    Task<StudentModel> GetStudentByName(string name);
    Task<string> AddStudent(StudentModel model);
    Task<string> UpdateStudent(StudentModel model);
    Task<string> DeleteStudent(int id);
}
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.DataContext;
using StudentManagementSystem.IRepositories;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly StudentDbContext _context;
        public StudentRepository(StudentDbContext context)
        {
            _context = context;
        }
        
        public async Task<IReadOnlyList<StudentModel>> GetAllStudents()
        {
            try
            {
                var studentList = await _context.Students.AsNoTracking().ToListAsync();
                return studentList;
            }
            catch (Exception)
            {
                return new List<StudentModel>();
            }
        }

        public async Task<StudentModel> GetStudentById(int id)
        {
            try
            {
                var student = await _context.Students.AsNoTracking().SingleOrDefaultAsync(s => s.Id == id);
                return student ?? new StudentModel();
            }
            catch (Exception)
            {
                return new StudentModel();
            }
        }

        public async Task<StudentModel> GetStudentByName(string name)
        {
            try
            {
                var student = await _context.Students.AsNoTracking().SingleOrDefaultAsync(s => s.Name == name);
                return student ?? new StudentModel();
            }
            catch (Exception)
            {
                return new StudentModel();
            }
        }

        public async Task<string> AddStudent(StudentModel model)
        {
            try
            {
                await _context.Students.AddAsync(model);
                await _context.SaveChangesAsync();

                return "Added Successfully";
            }
            catch (Exception ex)
            {
                return "Addition Failed: " + ex.Message;
            }

        }
        public async Task<string> UpdateStudent(StudentModel model)
        {
            try
            {
                _context.Students.Update(model);
                await _context.SaveChangesAsync();

                return "Updated Successfully";
            }
            catch (Exception ex)
            {
                return "Updation Failed: " + ex.Message;
            }
        }
        public async Task<string> DeleteStudent(int id)
        {
            try{
                var itemToDelete = await _context.Students.SingleOrDefaultAsync(x => x.Id == id);
                if(itemToDelete == null)
                {
                    return "No Student Found!";
                }

                _context.Students.Remove(itemToDelete);
                await _context.SaveChangesAsync();

                return "Deleted Successfully!";
            }
            catch (Exception ex)
            {
                return "Deletion Failed: " + ex.Message;
            }
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using StudentManagementSystem.Models;
using StudentManagementSystem.Services;

namespace StudentManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _studentService;
        public StudentController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpGet("getAllStudents")]
        public async Task<IActionResult> GetAllStudents()
        {
            var info = await _studentService.GetAllStudents();
            return Ok(info);
        }
        [HttpGet("getStudentById")]
        public async Task<IActionResult> GetStudentById(int id)
        {
            var info = await _studentService.GetStudentById(id);
            return Ok(info);
        }
        [HttpGet("getStudentByName")]
        public async Task<IActionResult> GetAllStudentByName(string name)
        {
            var info = await _studentService.GetStudentByName(name);
            return Ok(info);
        }
        [HttpPost("addStudent")]
        public async Task<IActionResult> AddStudent(StudentModel model)
        {
            var info = await _studentService.AddStudent(model);
            return Ok(info);
        }
        [HttpPut("updateStudent")]
        public IActionResult UpdateStudent(StudentModel model)
        {
            var info = _studentService.UpdateStudent(model);
            return Ok(info);
        }
        [HttpDelete("deleteStudent")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var info = await _studentService.DeleteStudent(id);
            return Ok(info);
        }
    }
}
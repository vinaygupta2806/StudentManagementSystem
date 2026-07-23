using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Models
{
    public class StudentModel
    {
        public int Id {get; set;}
        [Required]
        public string Name {get; set;} = string.Empty;
        [Required]
        public string Email {get; set;} = string.Empty;
        public int Age {get; set;}
        public string? Course {get; set;}
        public DateTime CreatedAt {get; set;} = DateTime.UtcNow;
    }
}
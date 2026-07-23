using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.DataContext
{
    public class StudentDbContext : DbContext
    {
        public StudentDbContext()
        {
            
        }

        public StudentDbContext(DbContextOptions<StudentDbContext> options) : base(options) { }

        public DbSet<StudentModel> Students => Set<StudentModel>();

        // protected override void OnModelCreating(ModelBuilder modelBuilder)
        // {
        //     modelBuilder.Entity<StudentModel>(entity =>
        //     {
        //         entity.ToTable("students");

        //         entity.HasKey(e => e.Id);

        //         entity.Property(x => x.Id).HasColumnName("id")
        //                                 .ValueGeneratedOnAdd()
        //                                 .UseIdentityColumn();

        //         entity.Property(e => e.Name).HasColumnName("name");
        //         entity.Property(e => e.Email).HasColumnName("email");
        //         entity.Property(e => e.Age).HasColumnName("age");
        //         entity.Property(e => e.Course).HasColumnName("course");
        //         entity.Property(e => e.CreatedAt).HasColumnName("created_at");
        //     });
        // }
    }
}
using Microsoft.EntityFrameworkCore;
using StudentMvcLab.Models;

namespace StudentMvcLab.Data;

public class StudentMvcLabContext : DbContext
{
    public StudentMvcLabContext(DbContextOptions<StudentMvcLabContext> options)
        : base(options)
    {
    }

    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Department>().HasData(
            new Department { Id = 1, Name = "College of Computer Studies" },
            new Department { Id = 2, Name = "College of Engineering" },
            new Department { Id = 3, Name = "College of Business Administration" });

        modelBuilder.Entity<Course>().HasData(
            new Course { Id = 1, Title = "ADET - Applications Development and Emerging Technologies", DepartmentId = 1 },
            new Course { Id = 2, Title = "OOP - Object-Oriented Programming", DepartmentId = 1 },
            new Course { Id = 3, Title = "DSA - Data Structures and Algorithms", DepartmentId = 1 },
            new Course { Id = 4, Title = "CIRCUITS - Electrical Circuits", DepartmentId = 2 },
            new Course { Id = 5, Title = "THERMO - Thermodynamics", DepartmentId = 2 },
            new Course { Id = 6, Title = "ACCTG - Financial Accounting", DepartmentId = 3 });

        modelBuilder.Entity<Student>().HasData(
            new Student { Id = 1, Name = "John Lemuek Plegaria", Age = 20, Course = "BS Information Technology" },
            new Student { Id = 2, Name = "Maria Clara Santos", Age = 21, Course = "BS Information Technology" },
            new Student { Id = 3, Name = "Juan Dela Cruz", Age = 22, Course = "BS Civil Engineering" },
            new Student { Id = 4, Name = "Ana Reyes", Age = 19, Course = "BS Business Administration" },
            new Student { Id = 5, Name = "Mark Villanueva", Age = 23, Course = "BS Information Technology" });

        modelBuilder.Entity<Enrollment>().HasData(
            new Enrollment { Id = 1, StudentId = 1, CourseId = 1 },
            new Enrollment { Id = 2, StudentId = 1, CourseId = 2 },
            new Enrollment { Id = 3, StudentId = 1, CourseId = 3 },
            new Enrollment { Id = 4, StudentId = 2, CourseId = 1 },
            new Enrollment { Id = 5, StudentId = 2, CourseId = 2 },
            new Enrollment { Id = 6, StudentId = 3, CourseId = 4 },
            new Enrollment { Id = 7, StudentId = 3, CourseId = 5 },
            new Enrollment { Id = 8, StudentId = 4, CourseId = 6 },
            new Enrollment { Id = 9, StudentId = 5, CourseId = 1 },
            new Enrollment { Id = 10, StudentId = 5, CourseId = 3 });
    }
}

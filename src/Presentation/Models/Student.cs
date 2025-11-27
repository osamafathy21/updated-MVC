namespace WebApplication1.Models
{
 public class Student
 {
 public int Id { get; set; }
 public int SSN { get; set; }
 public string Name { get; set; } = string.Empty;
 public int? Age { get; set; }
 public string? Email { get; set; }
 public string? Image { get; set; }
 public string? Address { get; set; }
 public int? DepartmentId { get; set; }

 public ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();
 }
}
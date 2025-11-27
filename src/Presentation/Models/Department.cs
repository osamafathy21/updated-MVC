namespace WebApplication1.Models
{
 public enum Branch { Science, Arts, Engineering, Business }

 public class Department
 {
 public int Id { get; set; }
 public string Name { get; set; } = string.Empty;
 public string Manager { get; set; } = string.Empty;
 public string? Location { get; set; }
 public Branch Branch { get; set; }

 // Navigation for views
 public ICollection<Course> Courses { get; set; } = new List<Course>();
 public ICollection<Instructor> Instructors { get; set; } = new List<Instructor>();
 }
}
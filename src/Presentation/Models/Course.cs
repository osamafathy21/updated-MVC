namespace WebApplication1.Models
{
 public class Course
 {
 public int Id { get; set; }
 public string Name { get; set; } = string.Empty;
 public int Degree { get; set; }
 public int MinDegree { get; set; }
 public string? Topic { get; set; }
 public int DepartmentId { get; set; }
 }
}
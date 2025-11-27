namespace WebApplication1.Models
{
 public class Instructor
 {
 public int Id { get; set; }
 public string Name { get; set; } = string.Empty;
 public int? Age { get; set; }
 public decimal? Salary { get; set; }
 public string? Address { get; set; }
 public string? Image { get; set; }
 public int DepartmentId { get; set; }
 }
}
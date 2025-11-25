using WebApplication1.Domain.Common;

namespace WebApplication1.Domain.Entities
{
    public class Instructor : IEntity
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime HireDate { get; set; }

        // Foreign Key to Department
        public int DepartmentId { get; set; }

        // Navigation properties
        public Department Department { get; set; } = default!;
        public ICollection<Course> Courses { get; set; } = new List<Course>(); // Many-to-Many via CourseInstructor
    }
}

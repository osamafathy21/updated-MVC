using WebApplication1.Domain.Common;

namespace WebApplication1.Domain.Entities
{
    public class Course : IEntity
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int Credits { get; set; }
        
        // Foreign Key to Department
        public int DepartmentId { get; set; }
        
        // Navigation properties
        public Department Department { get; set; } = default!;
        public ICollection<Grade> Grades { get; set; } = new List<Grade>();

        public ICollection<CourseInstructor> CourseInstructors { get; set; } = new List<CourseInstructor>();
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}

using WebApplication1.Domain.Common;

namespace WebApplication1.Domain.Entities
{
    public class Department : IEntity
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Manager { get; set; } = string.Empty; // Assuming Manager is a string name for simplicity

        // Navigation properties
        public ICollection<Course> Courses { get; set; } = new List<Course>();
        public ICollection<Instructor> Instructors { get; set; } = new List<Instructor>();
    }
}

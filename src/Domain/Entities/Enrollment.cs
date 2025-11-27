using WebApplication1.Domain.Common;

namespace WebApplication1.Domain.Entities
{
    public class Enrollment : IEntity
    {
        public int Id { get; set; }
        
        // Foreign Keys
        public int CourseId { get; set; }
        public int StudentId { get; set; }
        
        // Navigation properties
        public Course Course { get; set; } = default!;
        public Student Student { get; set; } = default!;

        // Grades collection
        public ICollection<Grade> Grades { get; set; } = new List<Grade>();
    }
}

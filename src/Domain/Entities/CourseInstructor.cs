using WebApplication1.Domain.Common;

namespace WebApplication1.Domain.Entities
{
    public class CourseInstructor : IEntity
    {
        public int Id { get; set; }
        
        // Foreign Keys
        public int CourseId { get; set; }
        public int InstructorId { get; set; }

        // Navigation properties
        public Course Course { get; set; } = default!;
        public Instructor Instructor { get; set; } = default!;
    }
}

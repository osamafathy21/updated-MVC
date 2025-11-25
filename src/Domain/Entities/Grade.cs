using WebApplication1.Domain.Common;

namespace WebApplication1.Domain.Entities
{
    public class Grade : IEntity
    {
        public int Id { get; set; }
        public string LetterGrade { get; set; } = string.Empty;
        public DateTime DateAwarded { get; set; }

        // Foreign Keys
        public int EnrollmentId { get; set; }
        public int StudentId { get; set; }
        public int CourseId { get; set; }

        // Navigation properties
        public Enrollment Enrollment { get; set; } = default!;
        public Student Student { get; set; } = default!;
        public Course Course { get; set; } = default!;
    }
}

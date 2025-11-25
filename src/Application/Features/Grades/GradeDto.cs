namespace WebApplication1.Application.Features.Grades
{
    public class GradeDto
    {
        public int Id { get; set; }
        public string LetterGrade { get; set; } = string.Empty;
        public DateTime DateAwarded { get; set; }
        public int EnrollmentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string CourseTitle { get; set; } = string.Empty;
    }
}

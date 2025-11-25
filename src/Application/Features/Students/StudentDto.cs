namespace WebApplication1.Application.Features.Students
{
    public class StudentDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public DateTime EnrollmentDate { get; set; }
    }
}

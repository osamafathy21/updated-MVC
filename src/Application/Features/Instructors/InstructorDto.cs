namespace WebApplication1.Application.Features.Instructors
{
    public class InstructorDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public DateTime HireDate { get; set; }
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; } = string.Empty;
    }
}

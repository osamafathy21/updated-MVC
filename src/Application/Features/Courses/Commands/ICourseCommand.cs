namespace WebApplication1.Application.Features.Courses.Commands
{
 public interface ICourseCommand
 {
 string Title { get; set; }
 int Credits { get; set; }
 int DepartmentId { get; set; }
 }
}

using MediatR;
using WebApplication1.Domain.Entities;
using WebApplication1.Domain.Repositories;

namespace WebApplication1.Application.Features.Courses.Commands
{
 public class DeleteCourseCommand : IRequest
 {
 public int Id { get; set; }
 }

 public class DeleteCourseCommandHandler : IRequestHandler<DeleteCourseCommand>
 {
 private readonly IRepository<Course> _courseRepository;
 private readonly IUnitOfWork _unitOfWork;

 public DeleteCourseCommandHandler(IRepository<Course> courseRepository, IUnitOfWork unitOfWork)
 {
 _courseRepository = courseRepository;
 _unitOfWork = unitOfWork;
 }

 public async Task Handle(DeleteCourseCommand request, CancellationToken cancellationToken)
 {
 var course = await _courseRepository.GetByIdAsync(request.Id, cancellationToken);
 if (course == null) throw new KeyNotFoundException($"Course with ID {request.Id} not found.");
 await _courseRepository.DeleteAsync(course, cancellationToken);
 await _unitOfWork.SaveChangesAsync(cancellationToken);
 }
 }
}

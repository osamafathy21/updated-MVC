using MediatR;
using AutoMapper;
using WebApplication1.Domain.Entities;
using WebApplication1.Domain.Repositories;

namespace WebApplication1.Application.Features.Enrollments.Commands
{
 public class UpdateEnrollmentCommand : IRequest
 {
 public int Id { get; set; }
 public int StudentId { get; set; }
 public int CourseId { get; set; }
 }

 public class UpdateEnrollmentCommandHandler : IRequestHandler<UpdateEnrollmentCommand>
 {
 private readonly IRepository<Enrollment> _repository;
 private readonly IUnitOfWork _unitOfWork;
 private readonly IMapper _mapper;

 public UpdateEnrollmentCommandHandler(IRepository<Enrollment> repository, IUnitOfWork unitOfWork, IMapper mapper)
 {
 _repository = repository;
 _unitOfWork = unitOfWork;
 _mapper = mapper;
 }

 public async Task Handle(UpdateEnrollmentCommand request, CancellationToken cancellationToken)
 {
 var entity = await _repository.GetByIdAsync(request.Id, cancellationToken) ?? throw new KeyNotFoundException($"Enrollment {request.Id} not found.");
 _mapper.Map(request, entity);
 await _repository.UpdateAsync(entity, cancellationToken);
 await _unitOfWork.SaveChangesAsync(cancellationToken);
 }
 }
}

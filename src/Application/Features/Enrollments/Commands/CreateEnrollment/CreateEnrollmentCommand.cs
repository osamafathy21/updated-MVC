using MediatR;
using AutoMapper;
using WebApplication1.Domain.Entities;
using WebApplication1.Domain.Repositories;

namespace WebApplication1.Application.Features.Enrollments.Commands
{
 public class CreateEnrollmentCommand : IRequest<int>
 {
 public int StudentId { get; set; }
 public int CourseId { get; set; }
 }

 public class CreateEnrollmentCommandHandler : IRequestHandler<CreateEnrollmentCommand, int>
 {
 private readonly IRepository<Enrollment> _repository;
 private readonly IUnitOfWork _unitOfWork;
 private readonly IMapper _mapper;

 public CreateEnrollmentCommandHandler(IRepository<Enrollment> repository, IUnitOfWork unitOfWork, IMapper mapper)
 {
 _repository = repository;
 _unitOfWork = unitOfWork;
 _mapper = mapper;
 }

 public async Task<int> Handle(CreateEnrollmentCommand request, CancellationToken cancellationToken)
 {
 var entity = _mapper.Map<Enrollment>(request);
 await _repository.AddAsync(entity, cancellationToken);
 await _unitOfWork.SaveChangesAsync(cancellationToken);
 return entity.Id;
 }
 }
}

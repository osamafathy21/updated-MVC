using MediatR;
using AutoMapper;
using WebApplication1.Domain.Entities;
using WebApplication1.Domain.Repositories;

namespace WebApplication1.Application.Features.Instructors.Commands
{
 public class CreateInstructorCommand : IRequest<int>
 {
 public string FirstName { get; set; } = string.Empty;
 public string LastName { get; set; } = string.Empty;
 public DateTime HireDate { get; set; }
 public int DepartmentId { get; set; }
 }

 public class CreateInstructorCommandHandler : IRequestHandler<CreateInstructorCommand, int>
 {
 private readonly IRepository<Instructor> _repository;
 private readonly IUnitOfWork _unitOfWork;
 private readonly IMapper _mapper;

 public CreateInstructorCommandHandler(IRepository<Instructor> repository, IUnitOfWork unitOfWork, IMapper mapper)
 {
 _repository = repository;
 _unitOfWork = unitOfWork;
 _mapper = mapper;
 }

 public async Task<int> Handle(CreateInstructorCommand request, CancellationToken cancellationToken)
 {
 var entity = _mapper.Map<Instructor>(request);
 await _repository.AddAsync(entity, cancellationToken);
 await _unitOfWork.SaveChangesAsync(cancellationToken);
 return entity.Id;
 }
 }
}

using MediatR;
using AutoMapper;
using WebApplication1.Domain.Entities;
using WebApplication1.Domain.Repositories;

namespace WebApplication1.Application.Features.Students.Commands
{
 public class CreateStudentCommand : IRequest<int>
 {
 public string FirstName { get; set; } = string.Empty;
 public string LastName { get; set; } = string.Empty;
 public DateTime EnrollmentDate { get; set; }
 }

 public class CreateStudentCommandHandler : IRequestHandler<CreateStudentCommand, int>
 {
 private readonly IRepository<Student> _repository;
 private readonly IUnitOfWork _unitOfWork;
 private readonly IMapper _mapper;

 public CreateStudentCommandHandler(IRepository<Student> repository, IUnitOfWork unitOfWork, IMapper mapper)
 {
 _repository = repository;
 _unitOfWork = unitOfWork;
 _mapper = mapper;
 }

 public async Task<int> Handle(CreateStudentCommand request, CancellationToken cancellationToken)
 {
 var entity = _mapper.Map<Student>(request);
 await _repository.AddAsync(entity, cancellationToken);
 await _unitOfWork.SaveChangesAsync(cancellationToken);
 return entity.Id;
 }
 }
}

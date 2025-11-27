using MediatR;
using AutoMapper;
using WebApplication1.Domain.Entities;
using WebApplication1.Domain.Repositories;

namespace WebApplication1.Application.Features.Students.Commands
{
 public class UpdateStudentCommand : IRequest
 {
 public int Id { get; set; }
 public string FirstName { get; set; } = string.Empty;
 public string LastName { get; set; } = string.Empty;
 public DateTime EnrollmentDate { get; set; }
 }

 public class UpdateStudentCommandHandler : IRequestHandler<UpdateStudentCommand>
 {
 private readonly IRepository<Student> _repository;
 private readonly IUnitOfWork _unitOfWork;
 private readonly IMapper _mapper;

 public UpdateStudentCommandHandler(IRepository<Student> repository, IUnitOfWork unitOfWork, IMapper mapper)
 {
 _repository = repository;
 _unitOfWork = unitOfWork;
 _mapper = mapper;
 }

 public async Task Handle(UpdateStudentCommand request, CancellationToken cancellationToken)
 {
 var entity = await _repository.GetByIdAsync(request.Id, cancellationToken) ?? throw new KeyNotFoundException($"Student {request.Id} not found.");
 _mapper.Map(request, entity);
 await _repository.UpdateAsync(entity, cancellationToken);
 await _unitOfWork.SaveChangesAsync(cancellationToken);
 }
 }
}

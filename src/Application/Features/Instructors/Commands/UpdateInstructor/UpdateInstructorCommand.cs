using MediatR;
using AutoMapper;
using WebApplication1.Domain.Entities;
using WebApplication1.Domain.Repositories;

namespace WebApplication1.Application.Features.Instructors.Commands
{
 public class UpdateInstructorCommand : IRequest
 {
 public int Id { get; set; }
 public string FirstName { get; set; } = string.Empty;
 public string LastName { get; set; } = string.Empty;
 public DateTime HireDate { get; set; }
 public int DepartmentId { get; set; }
 }

 public class UpdateInstructorCommandHandler : IRequestHandler<UpdateInstructorCommand>
 {
 private readonly IRepository<Instructor> _repository;
 private readonly IUnitOfWork _unitOfWork;
 private readonly IMapper _mapper;

 public UpdateInstructorCommandHandler(IRepository<Instructor> repository, IUnitOfWork unitOfWork, IMapper mapper)
 {
 _repository = repository;
 _unitOfWork = unitOfWork;
 _mapper = mapper;
 }

 public async Task Handle(UpdateInstructorCommand request, CancellationToken cancellationToken)
 {
 var entity = await _repository.GetByIdAsync(request.Id, cancellationToken) ?? throw new KeyNotFoundException($"Instructor {request.Id} not found.");
 _mapper.Map(request, entity);
 await _repository.UpdateAsync(entity, cancellationToken);
 await _unitOfWork.SaveChangesAsync(cancellationToken);
 }
 }
}

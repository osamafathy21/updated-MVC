using MediatR;
using AutoMapper;
using WebApplication1.Domain.Entities;
using WebApplication1.Domain.Repositories;

namespace WebApplication1.Application.Features.Grades.Commands
{
 public class UpdateGradeCommand : IRequest
 {
 public int Id { get; set; }
 public decimal Value { get; set; }
 }

 public class UpdateGradeCommandHandler : IRequestHandler<UpdateGradeCommand>
 {
 private readonly IRepository<Grade> _repository;
 private readonly IUnitOfWork _unitOfWork;
 private readonly IMapper _mapper;

 public UpdateGradeCommandHandler(IRepository<Grade> repository, IUnitOfWork unitOfWork, IMapper mapper)
 {
 _repository = repository;
 _unitOfWork = unitOfWork;
 _mapper = mapper;
 }

 public async Task Handle(UpdateGradeCommand request, CancellationToken cancellationToken)
 {
 var entity = await _repository.GetByIdAsync(request.Id, cancellationToken) ?? throw new KeyNotFoundException($"Grade {request.Id} not found.");
 _mapper.Map(request, entity);
 await _repository.UpdateAsync(entity, cancellationToken);
 await _unitOfWork.SaveChangesAsync(cancellationToken);
 }
 }
}

using MediatR;
using AutoMapper;
using WebApplication1.Domain.Entities;
using WebApplication1.Domain.Repositories;

namespace WebApplication1.Application.Features.Grades.Commands
{
 public class CreateGradeCommand : IRequest<int>
 {
 public int StudentId { get; set; }
 public int CourseId { get; set; }
 public decimal Value { get; set; }
 }

 public class CreateGradeCommandHandler : IRequestHandler<CreateGradeCommand, int>
 {
 private readonly IRepository<Grade> _repository;
 private readonly IUnitOfWork _unitOfWork;
 private readonly IMapper _mapper;

 public CreateGradeCommandHandler(IRepository<Grade> repository, IUnitOfWork unitOfWork, IMapper mapper)
 {
 _repository = repository;
 _unitOfWork = unitOfWork;
 _mapper = mapper;
 }

 public async Task<int> Handle(CreateGradeCommand request, CancellationToken cancellationToken)
 {
 var entity = _mapper.Map<Grade>(request);
 await _repository.AddAsync(entity, cancellationToken);
 await _unitOfWork.SaveChangesAsync(cancellationToken);
 return entity.Id;
 }
 }
}

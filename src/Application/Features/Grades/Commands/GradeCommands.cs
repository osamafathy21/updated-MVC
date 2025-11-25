using MediatR;
using AutoMapper;
using WebApplication1.Domain.Entities;
using WebApplication1.Domain.Repositories;

namespace WebApplication1.Application.Features.Grades.Commands
{
    // --- CREATE ---
    public class CreateGradeCommand : IRequest<int>
    {
        public string LetterGrade { get; set; } = string.Empty;
        public int EnrollmentId { get; set; }
        public int StudentId { get; set; }
        public int CourseId { get; set; }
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
            entity.DateAwarded = DateTime.UtcNow;
            await _repository.AddAsync(entity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return entity.Id;
        }
    }

    // --- UPDATE ---
    public class UpdateGradeCommand : IRequest
    {
        public int Id { get; set; }
        public string LetterGrade { get; set; } = string.Empty;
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
            entity.LetterGrade = request.LetterGrade;
            await _repository.UpdateAsync(entity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }

    // --- DELETE ---
    public class DeleteGradeCommand : IRequest
    {
        public int Id { get; set; }
    }

    public class DeleteGradeCommandHandler : IRequestHandler<DeleteGradeCommand>
    {
        private readonly IRepository<Grade> _repository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteGradeCommandHandler(IRepository<Grade> repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(DeleteGradeCommand request, CancellationToken cancellationToken)
        {
            var entity = await _repository.GetByIdAsync(request.Id, cancellationToken) ?? throw new KeyNotFoundException($"Grade {request.Id} not found.");
            await _repository.DeleteAsync(entity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}

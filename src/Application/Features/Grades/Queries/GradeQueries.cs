using MediatR;
using AutoMapper;
using WebApplication1.Domain.Entities;
using WebApplication1.Domain.Repositories;

namespace WebApplication1.Application.Features.Grades.Queries
{
    // --- GET ALL ---
    public class GetAllGradesQuery : IRequest<IEnumerable<GradeDto>>
    {
    }

    public class GetAllGradesQueryHandler : IRequestHandler<GetAllGradesQuery, IEnumerable<GradeDto>>
    {
        private readonly IRepository<Grade> _repository;
        private readonly IMapper _mapper;

        public GetAllGradesQueryHandler(IRepository<Grade> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<GradeDto>> Handle(GetAllGradesQuery request, CancellationToken cancellationToken)
        {
            var entities = await _repository.GetAllAsync(cancellationToken);
            return _mapper.Map<IEnumerable<GradeDto>>(entities);
        }
    }

    // --- GET BY ID ---
    public class GetGradeByIdQuery : IRequest<GradeDto>
    {
        public int Id { get; set; }
    }

    public class GetGradeByIdQueryHandler : IRequestHandler<GetGradeByIdQuery, GradeDto>
    {
        private readonly IRepository<Grade> _repository;
        private readonly IMapper _mapper;

        public GetGradeByIdQueryHandler(IRepository<Grade> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<GradeDto> Handle(GetGradeByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = await _repository.GetByIdAsync(request.Id, cancellationToken) ?? throw new KeyNotFoundException($"Grade {request.Id} not found.");
            return _mapper.Map<GradeDto>(entity);
        }
    }
}

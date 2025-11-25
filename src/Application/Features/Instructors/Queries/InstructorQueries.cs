using MediatR;
using AutoMapper;
using WebApplication1.Domain.Entities;
using WebApplication1.Domain.Repositories;

namespace WebApplication1.Application.Features.Instructors.Queries
{
    // --- GET ALL ---
    public class GetAllInstructorsQuery : IRequest<IEnumerable<InstructorDto>>
    {
    }

    public class GetAllInstructorsQueryHandler : IRequestHandler<GetAllInstructorsQuery, IEnumerable<InstructorDto>>
    {
        private readonly IRepository<Instructor> _repository;
        private readonly IMapper _mapper;

        public GetAllInstructorsQueryHandler(IRepository<Instructor> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<InstructorDto>> Handle(GetAllInstructorsQuery request, CancellationToken cancellationToken)
        {
            var entities = await _repository.GetAllAsync(cancellationToken);
            return _mapper.Map<IEnumerable<InstructorDto>>(entities);
        }
    }

    // --- GET BY ID ---
    public class GetInstructorByIdQuery : IRequest<InstructorDto>
    {
        public int Id { get; set; }
    }

    public class GetInstructorByIdQueryHandler : IRequestHandler<GetInstructorByIdQuery, InstructorDto>
    {
        private readonly IRepository<Instructor> _repository;
        private readonly IMapper _mapper;

        public GetInstructorByIdQueryHandler(IRepository<Instructor> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<InstructorDto> Handle(GetInstructorByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = await _repository.GetByIdAsync(request.Id, cancellationToken) ?? throw new KeyNotFoundException($"Instructor {request.Id} not found.");
            return _mapper.Map<InstructorDto>(entity);
        }
    }
}

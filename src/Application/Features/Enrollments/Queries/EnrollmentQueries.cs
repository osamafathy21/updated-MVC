using MediatR;
using AutoMapper;
using WebApplication1.Domain.Entities;
using WebApplication1.Domain.Repositories;

namespace WebApplication1.Application.Features.Enrollments.Queries
{
    // --- GET ALL ---
    public class GetAllEnrollmentsQuery : IRequest<IEnumerable<EnrollmentDto>>
    {
    }

    public class GetAllEnrollmentsQueryHandler : IRequestHandler<GetAllEnrollmentsQuery, IEnumerable<EnrollmentDto>>
    {
        private readonly IRepository<Enrollment> _repository;
        private readonly IMapper _mapper;

        public GetAllEnrollmentsQueryHandler(IRepository<Enrollment> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<EnrollmentDto>> Handle(GetAllEnrollmentsQuery request, CancellationToken cancellationToken)
        {
            var entities = await _repository.GetAllAsync(cancellationToken);
            return _mapper.Map<IEnumerable<EnrollmentDto>>(entities);
        }
    }

    // --- GET BY ID ---
    public class GetEnrollmentByIdQuery : IRequest<EnrollmentDto>
    {
        public int Id { get; set; }
    }

    public class GetEnrollmentByIdQueryHandler : IRequestHandler<GetEnrollmentByIdQuery, EnrollmentDto>
    {
        private readonly IRepository<Enrollment> _repository;
        private readonly IMapper _mapper;

        public GetEnrollmentByIdQueryHandler(IRepository<Enrollment> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<EnrollmentDto> Handle(GetEnrollmentByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = await _repository.GetByIdAsync(request.Id, cancellationToken) ?? throw new KeyNotFoundException($"Enrollment {request.Id} not found.");
            return _mapper.Map<EnrollmentDto>(entity);
        }
    }
}

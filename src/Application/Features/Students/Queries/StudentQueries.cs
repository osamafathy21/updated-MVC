using MediatR;
using AutoMapper;
using WebApplication1.Domain.Entities;
using WebApplication1.Domain.Repositories;

namespace WebApplication1.Application.Features.Students.Queries
{
    // --- GET ALL ---
    public class GetAllStudentsQuery : IRequest<IEnumerable<StudentDto>>
    {
    }

    public class GetAllStudentsQueryHandler : IRequestHandler<GetAllStudentsQuery, IEnumerable<StudentDto>>
    {
        private readonly IRepository<Student> _repository;
        private readonly IMapper _mapper;

        public GetAllStudentsQueryHandler(IRepository<Student> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<StudentDto>> Handle(GetAllStudentsQuery request, CancellationToken cancellationToken)
        {
            var entities = await _repository.GetAllAsync(cancellationToken);
            return _mapper.Map<IEnumerable<StudentDto>>(entities);
        }
    }

    // --- GET BY ID ---
    public class GetStudentByIdQuery : IRequest<StudentDto>
    {
        public int Id { get; set; }
    }

    public class GetStudentByIdQueryHandler : IRequestHandler<GetStudentByIdQuery, StudentDto>
    {
        private readonly IRepository<Student> _repository;
        private readonly IMapper _mapper;

        public GetStudentByIdQueryHandler(IRepository<Student> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<StudentDto> Handle(GetStudentByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = await _repository.GetByIdAsync(request.Id, cancellationToken) ?? throw new KeyNotFoundException($"Student {request.Id} not found.");
            return _mapper.Map<StudentDto>(entity);
        }
    }
}

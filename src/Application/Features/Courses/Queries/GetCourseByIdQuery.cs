using MediatR;
using AutoMapper;
using WebApplication1.Domain.Entities;
using WebApplication1.Domain.Repositories;

namespace WebApplication1.Application.Features.Courses.Queries
{
    public class GetCourseByIdQuery : IRequest<CourseDto>
    {
        public int Id { get; set; }
    }

    public class GetCourseByIdQueryHandler : IRequestHandler<GetCourseByIdQuery, CourseDto>
    {
        private readonly IRepository<Course> _courseRepository;
        private readonly IMapper _mapper;

        public GetCourseByIdQueryHandler(IRepository<Course> courseRepository, IMapper mapper)
        {
            _courseRepository = courseRepository;
            _mapper = mapper;
        }

        public async Task<CourseDto> Handle(GetCourseByIdQuery request, CancellationToken cancellationToken)
        {
            // Note: In a real app, the repository method would include Department navigation property
            var course = await _courseRepository.GetByIdAsync(request.Id, cancellationToken);

            if (course == null)
            {
                throw new KeyNotFoundException($"Course with ID {request.Id} not found.");
            }

            return _mapper.Map<CourseDto>(course);
        }
    }
}

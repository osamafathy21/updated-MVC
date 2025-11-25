using MediatR;
using AutoMapper;
using WebApplication1.Domain.Entities;
using WebApplication1.Domain.Repositories;

namespace WebApplication1.Application.Features.Courses.Queries
{
    public class GetAllCoursesQuery : IRequest<IEnumerable<CourseDto>>
    {
    }

    public class GetAllCoursesQueryHandler : IRequestHandler<GetAllCoursesQuery, IEnumerable<CourseDto>>
    {
        private readonly IRepository<Course> _courseRepository;
        private readonly IMapper _mapper;

        public GetAllCoursesQueryHandler(IRepository<Course> courseRepository, IMapper mapper)
        {
            _courseRepository = courseRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CourseDto>> Handle(GetAllCoursesQuery request, CancellationToken cancellationToken)
        {
            // Note: In a real app, the repository method would include Department navigation property
            var courses = await _courseRepository.GetAllAsync(cancellationToken);
            return _mapper.Map<IEnumerable<CourseDto>>(courses);
        }
    }
}

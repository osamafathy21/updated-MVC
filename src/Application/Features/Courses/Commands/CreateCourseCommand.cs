using MediatR;
using AutoMapper;
using WebApplication1.Domain.Entities;
using WebApplication1.Domain.Repositories;

namespace WebApplication1.Application.Features.Courses.Commands
{
    public class CreateCourseCommand : IRequest<int>
    {
        public string Title { get; set; } = string.Empty;
        public int Credits { get; set; }
        public int DepartmentId { get; set; }
    }

    public class CreateCourseCommandHandler : IRequestHandler<CreateCourseCommand, int>
    {
        private readonly IRepository<Course> _courseRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreateCourseCommandHandler(IRepository<Course> courseRepository, IUnitOfWork unitOfWork, IMapper mapper)
        {
            _courseRepository = courseRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<int> Handle(CreateCourseCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var course = _mapper.Map<Course>(request);
                await _courseRepository.AddAsync(course, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                return course.Id;
            }
            catch (Exception ex)
            {
                // Log the exception (e.g., using ILogger)
                throw new ApplicationException($"An error occurred while creating the course: {ex.Message}", ex);
            }
        }
    }
}

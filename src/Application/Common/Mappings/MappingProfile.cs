using AutoMapper;
using WebApplication1.Domain.Entities;
using WebApplication1.Application.Features.Courses;
using WebApplication1.Application.Features.Courses.Commands;
using WebApplication1.Application.Features.Departments.Commands;
using WebApplication1.Application.Features.Departments;
using WebApplication1.Application.Features.Instructors;
using WebApplication1.Application.Features.Instructors.Commands;
using WebApplication1.Application.Features.Students.Commands;
using WebApplication1.Application.Features.Grades.Commands;
using WebApplication1.Application.Features.Students;
using WebApplication1.Application.Features.Enrollments;
using WebApplication1.Application.Features.Grades;
using WebApplication1.Application.Features.Enrollments.Commands;

namespace WebApplication1.Application.Common.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Entity to DTO
            CreateMap<Course, CourseDto>()
                .ForMember(dest => dest.DepartmentName, opt => opt.MapFrom(src => src.Department.Name));

            // Command to Entity
            CreateMap<CreateCourseCommand, Course>();
            CreateMap<UpdateCourseCommand, Course>();
            
            // Department Mappings
            CreateMap<Department, DepartmentDto>();
            CreateMap<CreateDepartmentCommand, Department>();
            CreateMap<UpdateDepartmentCommand, Department>();

            // Instructor Mappings
            CreateMap<Instructor, InstructorDto>()
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.FirstName + " " + src.LastName))
                .ForMember(dest => dest.DepartmentName, opt => opt.MapFrom(src => src.Department.Name));
            CreateMap<CreateInstructorCommand, Instructor>();
            CreateMap<UpdateInstructorCommand, Instructor>();

            // Student Mappings
            CreateMap<Student, StudentDto>()
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.FirstName + " " + src.LastName));
            CreateMap<CreateStudentCommand, Student>();
            CreateMap<UpdateStudentCommand, Student>();

            // Enrollment Mappings
            CreateMap<Enrollment, EnrollmentDto>()
                .ForMember(dest => dest.CourseTitle, opt => opt.MapFrom(src => src.Course.Title))
                .ForMember(dest => dest.StudentName, opt => opt.MapFrom(src => src.Student.FirstName + " " + src.Student.LastName));
            CreateMap<CreateEnrollmentCommand, Enrollment>();
            CreateMap<UpdateEnrollmentCommand, Enrollment>();

            // Grade Mappings
            CreateMap<Grade, GradeDto>()
                .ForMember(dest => dest.StudentName, opt => opt.MapFrom(src => src.Student.FirstName + " " + src.Student.LastName))
                .ForMember(dest => dest.CourseTitle, opt => opt.MapFrom(src => src.Course.Title));
            CreateMap<CreateGradeCommand, Grade>();
            CreateMap<UpdateGradeCommand, Grade>();
        }
    }
}

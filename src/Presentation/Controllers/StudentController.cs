using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Application.Features.Students.Commands;
using WebApplication1.Application.Features.Students.Queries;

namespace WebApplication1.Presentation.Controllers
{
    [Authorize(Roles = "Admin,Instructor")] // Admin and Instructor can manage Students
    public class StudentController : Controller
    {
        private readonly IMediator _mediator;

        public StudentController(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<IActionResult> Index()
        {
            var query = new GetAllStudentsQuery();
            var students = await _mediator.Send(query);
            return View(students);
        }

        // Other CRUD actions follow the same pattern as DepartmentController, dispatching the respective Commands/Queries.
    }
}

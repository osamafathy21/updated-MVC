using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Application.Features.Grades.Commands;
using WebApplication1.Application.Features.Grades.Queries;

namespace WebApplication1.Presentation.Controllers
{
    [Authorize(Roles = "Admin,Instructor")] // Admin and Instructor can manage Grades
    public class GradeController : Controller
    {
        private readonly IMediator _mediator;

        public GradeController(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<IActionResult> Index()
        {
            // Logic here would filter by Instructor's assigned courses
            var query = new GetAllGradesQuery();
            var grades = await _mediator.Send(query);
            return View(grades);
        }

        // Other CRUD actions follow the same pattern as DepartmentController, dispatching the respective Commands/Queries.
    }
}

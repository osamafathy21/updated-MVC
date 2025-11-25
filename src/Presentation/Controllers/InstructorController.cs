using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Application.Features.Instructors.Commands;
using WebApplication1.Application.Features.Instructors.Queries;

namespace WebApplication1.Presentation.Controllers
{
    [Authorize(Roles = "Admin")] // Only Admin can manage Instructors
    public class InstructorController : Controller
    {
        private readonly IMediator _mediator;

        public InstructorController(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<IActionResult> Index()
        {
            var query = new GetAllInstructorsQuery();
            var instructors = await _mediator.Send(query);
            return View(instructors);
        }

        // Other CRUD actions follow the same pattern as DepartmentController, dispatching the respective Commands/Queries.
        // For brevity, only Index is shown, but all CRUD methods would be implemented here.
    }
}

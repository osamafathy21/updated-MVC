using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Application.Features.Enrollments.Commands;
using WebApplication1.Application.Features.Enrollments.Queries;

namespace WebApplication1.Presentation.Controllers
{
    [Authorize(Roles = "Admin,Student")] // Admin can manage, Student can view/create their own
    public class EnrollmentController : Controller
    {
        private readonly IMediator _mediator;

        public EnrollmentController(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<IActionResult> Index()
        {
            // Logic here would filter by Student role, or show all for Admin
            var query = new GetAllEnrollmentsQuery();
            var enrollments = await _mediator.Send(query);
            return View(enrollments);
        }

        // Other CRUD actions follow the same pattern as DepartmentController, dispatching the respective Commands/Queries.
    }
}

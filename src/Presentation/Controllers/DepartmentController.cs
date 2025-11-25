using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Application.Features.Departments.Commands;
using WebApplication1.Application.Features.Departments.Queries;

namespace WebApplication1.Presentation.Controllers
{
    [Authorize(Roles = "Admin")] // Only Admin can manage Departments
    public class DepartmentController : Controller
    {
        private readonly IMediator _mediator;

        public DepartmentController(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<IActionResult> Index()
        {
            var query = new GetAllDepartmentsQuery();
            var departments = await _mediator.Send(query);
            return View(departments);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateDepartmentCommand command)
        {
            if (!ModelState.IsValid) return View(command);
            await _mediator.Send(command);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var dto = await _mediator.Send(new GetDepartmentByIdQuery { Id = id });
            var command = new UpdateDepartmentCommand { Id = dto.Id, Name = dto.Name, Manager = dto.Manager };
            return View(command);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateDepartmentCommand command)
        {
            if (id != command.Id || !ModelState.IsValid) return View(command);
            await _mediator.Send(command);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var dto = await _mediator.Send(new GetDepartmentByIdQuery { Id = id });
            return View(dto);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _mediator.Send(new DeleteDepartmentCommand { Id = id });
            return RedirectToAction(nameof(Index));
        }
    }
}

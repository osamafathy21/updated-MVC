using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Application.Features.Instructors.Commands;
using WebApplication1.Application.Features.Instructors.Queries;

namespace WebApplication1.Presentation.Controllers
{
    [Authorize]
    public class InstructorController : Controller
    {
        private readonly IMediator _mediator;

        public InstructorController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // GET: Instructor/Index
        public async Task<IActionResult> Index()
        {
            var query = new GetAllInstructorsQuery();
            var instructors = await _mediator.Send(query);
            return View("GetAll", instructors);
        }

        // Compatibility
        public IActionResult GetAll()
        {
            return RedirectToAction(nameof(Index));
        }

        // GET: Instructor/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var dto = await _mediator.Send(new GetInstructorByIdQuery { Id = id });
            return View("Details", dto);
        }

        // GET: Instructor/Add
        [Authorize(Roles = "Admin")]
        public IActionResult Add()
        {
            return View("Add");
        }

        // POST: Instructor/Add
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Add(CreateInstructorCommand command)
        {
            if (!ModelState.IsValid) return View("Add", command);
            var id = await _mediator.Send(command);
            return RedirectToAction(nameof(Index));
        }

        // GET: Instructor/Edit/5
        [Authorize(Roles = "Admin,Instructor")]
        public async Task<IActionResult> Edit(int id)
        {
            var dto = await _mediator.Send(new GetInstructorByIdQuery { Id = id });
            var command = new UpdateInstructorCommand
            {
                Id = dto.Id,
                FirstName = dto.FullName.Split(' ').FirstOrDefault() ?? string.Empty,
                LastName = dto.FullName.Split(' ').Skip(1).FirstOrDefault() ?? string.Empty,
                HireDate = dto.HireDate,
                DepartmentId = dto.DepartmentId
            };
            return View("Edit", command);
        }

        // POST: Instructor/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Instructor")]
        public async Task<IActionResult> Edit(int id, UpdateInstructorCommand command)
        {
            if (id != command.Id) return NotFound();
            if (!ModelState.IsValid) return View("Edit", command);
            await _mediator.Send(command);
            return RedirectToAction(nameof(Index));
        }

        // POST: Instructor/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _mediator.Send(new DeleteInstructorCommand { Id = id });
            return RedirectToAction(nameof(Index));
        }
    }
}

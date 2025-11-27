using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Application.Features.Students.Commands;
using WebApplication1.Application.Features.Students.Queries;

namespace WebApplication1.Presentation.Controllers
{
    [Authorize]
    public class StudentController : Controller
    {
        private readonly IMediator _mediator;

        public StudentController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // GET: Student/Index -> show list (GetAll view used)
        [Authorize(Roles = "Admin,Instructor")]
        public async Task<IActionResult> Index()
        {
            var query = new GetAllStudentsQuery();
            var students = await _mediator.Send(query);
            return View("getall", students);
        }

        // Compatibility for old links
        [Authorize(Roles = "Admin,Instructor")]
        public IActionResult GetAll()
        {
            return RedirectToAction(nameof(Index));
        }

        // GET: Student/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var dto = await _mediator.Send(new GetStudentByIdQuery { Id = id });
            return View("Details", dto);
        }

        // GET: Student/Add
        [Authorize(Roles = "Admin")]
        public IActionResult Add()
        {
            return View("Add");
        }

        // POST: Student/Add
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Add(CreateStudentCommand command)
        {
            if (!ModelState.IsValid) return View("Add", command);
            var id = await _mediator.Send(command);
            return RedirectToAction(nameof(Index));
        }

        // GET: Student/Edit/5
        [Authorize(Roles = "Admin,Instructor")]
        public async Task<IActionResult> Edit(int id)
        {
            var dto = await _mediator.Send(new GetStudentByIdQuery { Id = id });
            var command = new UpdateStudentCommand
            {
                Id = dto.Id,
                // split full name into first/last
                FirstName = dto.FullName.Split(' ').FirstOrDefault() ?? string.Empty,
                LastName = dto.FullName.Split(' ').Skip(1).FirstOrDefault() ?? string.Empty,
                EnrollmentDate = dto.EnrollmentDate
            };
            return View("Edit", command);
        }

        // POST: Student/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Instructor")]
        public async Task<IActionResult> Edit(int id, UpdateStudentCommand command)
        {
            if (id != command.Id) return NotFound();
            if (!ModelState.IsValid) return View("Edit", command);
            await _mediator.Send(command);
            return RedirectToAction(nameof(Index));
        }

        // POST: Student/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _mediator.Send(new DeleteStudentCommand { Id = id });
            return RedirectToAction(nameof(Index));
        }
    }
}

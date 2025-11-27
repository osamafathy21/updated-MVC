using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebApplication1.Application.Features.Courses.Commands;
using WebApplication1.Application.Features.Courses.Queries;
using WebApplication1.Application.Features.Departments.Queries;

namespace WebApplication1.Presentation.Controllers
{
    [Authorize]
    public class CourseController : Controller
    {
        private readonly IMediator _mediator;

        public CourseController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // GET: Course/Index - any authenticated user can view list
        public async Task<IActionResult> Index()
        {
            var query = new GetAllCoursesQuery();
            var courses = await _mediator.Send(query);
            return View(courses);
        }

        // Compatibility: support older GetAll links
        public IActionResult GetAll()
        {
            return RedirectToAction(nameof(Index));
        }

        // GET: Course/Details/{id} (Accessible by all authenticated users)
        public async Task<IActionResult> Details(int id)
        {
            var query = new GetCourseByIdQuery { Id = id };
            var course = await _mediator.Send(query);
            return View(course);
        }

        // GET: Course/Create (Accessible by Admin only)
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create()
        {
            var departments = await _mediator.Send(new GetAllDepartmentsQuery());
            ViewBag.Departments = new SelectList(departments, "Id", "Name");
            return View(new CreateCourseCommand());
        }

        // POST: Course/Create (Accessible by Admin only)
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(CreateCourseCommand command)
        {
            if (!ModelState.IsValid)
            {
                var departments = await _mediator.Send(new GetAllDepartmentsQuery());
                ViewBag.Departments = new SelectList(departments, "Id", "Name");
                return View(command);
            }

            try
            {
                var courseId = await _mediator.Send(command);
                return RedirectToAction(nameof(Index));
            }
            catch (ApplicationException ex)
            {
                ModelState.AddModelError("", ex.Message);
                var departments = await _mediator.Send(new GetAllDepartmentsQuery());
                ViewBag.Departments = new SelectList(departments, "Id", "Name");
                return View(command);
            }
        }

        // GET: Course/Edit/{id} (Accessible by Admin and Instructor)
        [Authorize(Roles = "Admin,Instructor")]
        public async Task<IActionResult> Edit(int id)
        {
            var query = new GetCourseByIdQuery { Id = id };
            var courseDto = await _mediator.Send(query);

            // Map DTO back to UpdateCommand for the form
            var command = new UpdateCourseCommand
            {
                Id = courseDto.Id,
                Title = courseDto.Title,
                Credits = courseDto.Credits,
                DepartmentId = courseDto.DepartmentId
            };

            var departments = await _mediator.Send(new GetAllDepartmentsQuery());
            ViewBag.Departments = new SelectList(departments, "Id", "Name", command.DepartmentId);

            return View(command);
        }

        // POST: Course/Edit/{id} (Accessible by Admin and Instructor)
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Instructor")]
        public async Task<IActionResult> Edit(int id, UpdateCourseCommand command)
        {
            if (id != command.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                var departments = await _mediator.Send(new GetAllDepartmentsQuery());
                ViewBag.Departments = new SelectList(departments, "Id", "Name", command.DepartmentId);
                return View(command);
            }

            try
            {
                await _mediator.Send(command);
                return RedirectToAction(nameof(Index));
            }
            catch (ApplicationException ex)
            {
                ModelState.AddModelError("", ex.Message);
                var departments = await _mediator.Send(new GetAllDepartmentsQuery());
                ViewBag.Departments = new SelectList(departments, "Id", "Name", command.DepartmentId);
                return View(command);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        // POST: Course/Delete/{id} (Accessible by Admin only)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var command = new DeleteCourseCommand { Id = id };
            try
            {
                await _mediator.Send(command);
                return RedirectToAction(nameof(Index));
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}

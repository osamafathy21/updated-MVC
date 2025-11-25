
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Filters;
using WebApplication1.Models;
using WebApplication1.Repository;

namespace WebApplication1.Controllers
{
    [Authorize]
    public class StudentController : Controller
    {
        private readonly IGenericRepository<Student> _studentRepo;
        private readonly IGenericRepository<Course> _courseRepo;
        private readonly IGenericRepository<Department> _departmentRepo;
        private readonly IGenericRepository<StudentCourse> _studentCourseRepo;

        public StudentController(
            IGenericRepository<Student> studentRepo,
            IGenericRepository<Course> courseRepo,
            IGenericRepository<Department> departmentRepo,
            IGenericRepository<StudentCourse> studentCourseRepo)
        {
            _studentRepo = studentRepo;
            _courseRepo = courseRepo;
            _departmentRepo = departmentRepo;
            _studentCourseRepo = studentCourseRepo;
        }

        [AcceptVerbs("GET", "POST")]
        public IActionResult CheckEmail(string email, int ssn)
        {
            bool exists = _studentRepo.GetAll()
                .Any(s => s.Email.ToLower() == email.ToLower() && s.SSN != ssn);

            if (exists)
                return Json($"Email '{email}' is already in use.");

            return Json(true);
        }

        [Route("allstudents")]
        public IActionResult GetAll()
        {
            var students = _studentRepo.GetAll().ToList();
            return View(students);
        }

        public IActionResult GetById(int id)
        {
            var student = _studentRepo.GetById(id);
            if (student == null)
                return NotFound();

            return View(student);
        }

        // ✅ Add (GET)
        public IActionResult Add()
        {
            ViewBag.Departments = new SelectList(_departmentRepo.GetAll(), "Id", "Name");
            ViewBag.Courses = new MultiSelectList(_courseRepo.GetAll(), "Id", "Name");
            return View(new Student());
        }

        // ✅ Add (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(Student student, List<int>? selectedCourses)
        {
            // --- 1. Check for Department Requirement ---
            var allDepartments = _departmentRepo.GetAll().ToList();
            bool departmentsExist = allDepartments.Any();

            if (departmentsExist && student.DepartmentId == null)
            {
                // Add a model error if departments exist but the student has no DepartmentId selected.
                ModelState.AddModelError("DepartmentId", "A department must be selected.");
            }

            // --- 2. Check for Email Uniqueness (Existing Logic) ---
            bool emailExists = _studentRepo.GetAll().Any(s => s.Email == student.Email);
            if (emailExists)
                ModelState.AddModelError("Email", "This email is already used by another student.");

            // --- 3. Handle Invalid State ---
            if (!ModelState.IsValid)
            {
                // Re-populate ViewBags on error
                ViewBag.Departments = new SelectList(allDepartments, "Id", "Name", student.DepartmentId);
                ViewBag.Courses = new MultiSelectList(_courseRepo.GetAll(), "Id", "Name", selectedCourses);
                return View(student);
            }

            // --- 4. 🛑 ENFORCE DEPARTMENT ASSIGNMENT (The required update) ---
            // If validation passed but no department was selected, auto-assign to the default ID.
            if (student.DepartmentId == null)
            {
                // IMPORTANT: Ensure ID 1 exists in your Departments table and is non-deletable.
                const int UNASSIGNED_DEPT_ID = 1;
                student.DepartmentId = UNASSIGNED_DEPT_ID;

                // Note: You must ensure your Student.DepartmentId property is 'int?' (nullable) 
                // to receive the null value initially, but the database column must be configured 
                // to accept the assigned UNASSIGNED_DEPT_ID.
            }

            // --- 5. Save Student and Courses (Existing Logic) ---
            _studentRepo.Add(student);
            _studentRepo.Save(); // Save to ensure student.SSN is available for the join table

            if (selectedCourses != null && selectedCourses.Any())
            {
                foreach (var cid in selectedCourses)
                {
                    _studentCourseRepo.Add(new StudentCourse
                    {
                        StudentSSN = student.SSN,
                        CourseId = cid
                    });
                }
                _studentCourseRepo.Save();
            }

            return RedirectToAction(nameof(GetAll));
        }
        //public IActionResult Add(Student student, List<int>? selectedCourses)
        //{
        //    bool emailExists = _studentRepo.GetAll().Any(s => s.Email == student.Email);
        //    if (emailExists)
        //        ModelState.AddModelError("Email", "This email is already used by another student.");

        //    if (!ModelState.IsValid)
        //    {
        //        ViewBag.Departments = new SelectList(_departmentRepo.GetAll(), "Id", "Name", student.DepartmentId);
        //        ViewBag.Courses = new MultiSelectList(_courseRepo.GetAll(), "Id", "Name", selectedCourses);
        //        return View(student);
        //    }

        //    _studentRepo.Add(student);
        //    _studentRepo.Save();

        //    if (selectedCourses != null && selectedCourses.Any())
        //    {
        //        foreach (var cid in selectedCourses)
        //        {
        //            _studentCourseRepo.Add(new StudentCourse
        //            {
        //                StudentSSN = student.SSN,
        //                CourseId = cid
        //            });
        //        }
        //        _studentCourseRepo.Save();
        //    }

        //    return RedirectToAction(nameof(GetAll));
        //}

        public IActionResult Edit(int id)
        {
            var student = _studentRepo.GetAll()
                .FirstOrDefault(s => s.SSN == id);

            if (student == null)
                return NotFound();

            var selectedCourses = _studentCourseRepo.GetAll()
                .Where(sc => sc.StudentSSN == student.SSN)
                .Select(sc => sc.CourseId)
                .ToList();

            ViewBag.Departments = new SelectList(_departmentRepo.GetAll(), "Id", "Name", student.DepartmentId);
            ViewBag.Courses = new MultiSelectList(_courseRepo.GetAll(), "Id", "Name", selectedCourses);

            return View(student);
        }

        // ✅ Edit ()
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Student student, int[]? selectedCourses)
        {
            // ✅ Check if email already exists
            bool emailExists = _studentRepo.GetAll()
                .Any(s => s.Email.ToLower() == student.Email.ToLower() && s.SSN != student.SSN);
            if (emailExists)
                ModelState.AddModelError("Email", $"Email '{student.Email}' is already in use.");

            if (!ModelState.IsValid)
            {
                ViewBag.Departments = new SelectList(_departmentRepo.GetAll(), "Id", "Name", student.DepartmentId);
                ViewBag.Courses = new MultiSelectList(_courseRepo.GetAll(), "Id", "Name", selectedCourses);
                return View(student);
            }

            // ✅ 1. Get the old student from DB
            var existingStudent = _studentRepo.GetAll()
                .FirstOrDefault(s => s.SSN == student.SSN);

            if (existingStudent == null)
                return NotFound();

            // ✅ 2. Update the properties
            existingStudent.Name = student.Name;
            existingStudent.Email = student.Email;
            existingStudent.Age = student.Age;
            existingStudent.Address = student.Address;
            existingStudent.DepartmentId = student.DepartmentId;

            _studentRepo.Update(existingStudent);
            _studentRepo.Save();

            // ✅ 3. Update student courses
            var oldCourses = _studentCourseRepo.GetAll()
                .Where(sc => sc.StudentSSN == student.SSN)
                .ToList();

            foreach (var c in oldCourses)
                _studentCourseRepo.Delete(c);
            _studentCourseRepo.Save();

            if (selectedCourses != null && selectedCourses.Any())
            {
                foreach (var courseId in selectedCourses)
                    _studentCourseRepo.Add(new StudentCourse
                    {
                        StudentSSN = student.SSN,
                        CourseId = courseId
                    });

                _studentCourseRepo.Save();
            }

            return RedirectToAction(nameof(GetAll));
        }


        // ✅ Delete
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var student = _studentRepo.GetById(id);
            if (student == null)
                return Json(new { success = false, message = "Student not found." });

            _studentRepo.Delete(student);
            _studentRepo.Save();

            return Json(new { success = true, message = "✅ Student deleted successfully." });
        }

        // ✅ Details
        public IActionResult Details(int id)
        {
            var student = _studentRepo.GetAll()
                .FirstOrDefault(s => s.SSN == id);

            if (student == null)
                return NotFound();

            // ✅ حمّل بيانات الـ StudentCourse والـ Course
            var studentCourses = _studentCourseRepo.GetAll()
                .Where(sc => sc.StudentSSN == student.SSN)
                .Select(sc =>
                {
                    sc.Course = _courseRepo.GetById(sc.CourseId);
                    return sc;
                })
                .ToList();

            ViewBag.StudentCourses = studentCourses;
            return View(student);
        }

        // ✅ Update Grade
        [HttpPost]
        public IActionResult UpdateGrade(int studentSSN, int courseId, double grade)
        {
            var record = _studentCourseRepo.GetAll()
                .FirstOrDefault(sc => sc.StudentSSN == studentSSN && sc.CourseId == courseId);

            if (record == null)
                return NotFound();

            record.Grade = grade;
            _studentCourseRepo.Update(record);
            _studentCourseRepo.Save();

            return RedirectToAction("Details", new { id = studentSSN });
        }
    }
}

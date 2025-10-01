using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Controllers
{
	[Authorize(Roles = "Admin,Teacher")]
	public class TeacherController : Controller
	{
		private readonly ApplicationDbContext _context;
		private readonly UserManager<IdentityUser> _userManager;

		public TeacherController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
		{
			_context = context;
			_userManager = userManager;
		}

		// ✅ Teacher Dashboard
		[Authorize(Roles = "Teacher")]
		public IActionResult Dashboard()
		{
			ViewBag.Role = "Teacher";
			return View();
		}

		// ✅ Teacher List (only Admin)
		[Authorize(Roles = "Admin")]
		public IActionResult Index()
		{
			var teachers = _context.Teachers.ToList();
			return View(teachers);
		}

		// GET: Create Teacher
		public IActionResult Create()
		{
			ViewBag.Users = _userManager.Users.ToList();
			return View();
		}

		[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Create(Teacher teacher, string userId)
{
    if (!ModelState.IsValid)
    {
        ViewBag.Users = _userManager.Users.ToList();
        return View(teacher);
    }

    var user = await _userManager.FindByIdAsync(userId);
    if (user == null)
    {
        ModelState.AddModelError("", "Invalid user selected");
        ViewBag.Users = _userManager.Users.ToList();
        return View(teacher);
    }

    teacher.UserId = user.Id;
    _context.Teachers.Add(teacher);
    await _context.SaveChangesAsync();

    // ✅ Role assign karo
    await _userManager.AddToRoleAsync(user, "Teacher");

    return RedirectToAction(nameof(Index));
}


		// ✅ Edit Teacher
		[Authorize(Roles = "Admin")]
		public IActionResult Edit(int id)
		{
			var teacher = _context.Teachers.Find(id);
			if (teacher == null) return NotFound();
			return View(teacher);
		}

		[HttpPost]
		[Authorize(Roles = "Admin")]
		public IActionResult Edit(Teacher teacher)
		{
			if (ModelState.IsValid)
			{
				_context.Teachers.Update(teacher);
				_context.SaveChanges();
				return RedirectToAction("Index");
			}
			return View(teacher);
		}

		// ✅ Delete Teacher
		[Authorize(Roles = "Admin")]
		public IActionResult Delete(int id)
		{
			var teacher = _context.Teachers.Find(id);
			if (teacher == null) return NotFound();

			_context.Teachers.Remove(teacher);
			_context.SaveChanges();
			return RedirectToAction("Index");
		}

		// ✅ Teacher View Students
		[Authorize(Roles = "Teacher")]
		public IActionResult ViewStudents()
		{
			var students = _context.Students.ToList();
			return View(students);
		}

		// ✅ Upload Results
		[Authorize(Roles = "Teacher")]
		public IActionResult UploadResult()
		{
			var students = _context.Students.ToList();
			return View(students);
		}

		[HttpPost]
		[Authorize(Roles = "Teacher")]
		public IActionResult UploadResult(int studentId, int marksObtained)
		{
			var result = _context.Results.FirstOrDefault(r => r.StudentId == studentId);
			if (result != null)
			{
				result.MarksObtained = marksObtained;
				_context.Results.Update(result);
			}
			else
			{
				_context.Results.Add(new Result
				{
					StudentId = studentId,
					MarksObtained = marksObtained,
					TotalMarks = 100
				});
			}
			_context.SaveChanges();
			return RedirectToAction("UploadResult");
		}
	}
}

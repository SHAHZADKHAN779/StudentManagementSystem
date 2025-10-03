using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Controllers
{
	[Authorize(Roles = "Admin,Teacher,Student")]
	public class StudentController : Controller
	{
		private readonly ApplicationDbContext _context;
		private readonly UserManager<IdentityUser> _userManager;

		public StudentController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
		{
			_context = context;
			_userManager = userManager;
		}

		// ✅ Student Dashboard
		[Authorize(Roles = "Student")]
		public async Task<IActionResult> Dashboard()
		{
			var user = await _userManager.GetUserAsync(User);
			var student = await _context.Students.FirstOrDefaultAsync(s => s.UserId == user.Id);

			if (student == null)
			{
				return Content("No profile found for this student.");
			}

			return View(student);
		}

		// ✅ Student List
		
		[Authorize(Roles = "Admin,Teacher")]
		public IActionResult Index()
		{
			var students = _context.Students.ToList();
			return View(students);
		}

		// GET: Create Student
		public IActionResult Create()
		{
			ViewBag.Users = _userManager.Users.ToList();
			return View();
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Create(Student student, string userId)
		{
			if (!ModelState.IsValid)
			{
				ViewBag.Users = _userManager.Users.ToList();
				return View(student);
			}

			// Student ko IdentityUser se link karo
			var user = await _userManager.FindByIdAsync(userId);
			if (user == null)
			{
				ModelState.AddModelError("", "Invalid user selected");
				ViewBag.Users = _userManager.Users.ToList();
				return View(student);
			}

			student.UserId = user.Id;
			_context.Students.Add(student);
			await _context.SaveChangesAsync();

			// ✅ Role assign karo
			await _userManager.AddToRoleAsync(user, "Student");

			return RedirectToAction(nameof(Index));
		}


		// ✅ Edit Student
		[Authorize(Roles = "Admin,Teacher")]
		public IActionResult Edit(int id)
		{
			var student = _context.Students.Find(id);
			if (student == null) return NotFound();
			return View(student);
		}

		[HttpPost]
		[Authorize(Roles = "Admin,Teacher")]
		public IActionResult Edit(Student student)
		{
			if (ModelState.IsValid)
			{
				_context.Students.Update(student);
				_context.SaveChanges();
				return RedirectToAction("Index");
			}
			return View(student);
		}

		// ✅ Delete Student
		[Authorize(Roles = "Admin")]
		public IActionResult Delete(int id)
		{
			var student = _context.Students.Find(id);
			if (student == null) return NotFound();

			_context.Students.Remove(student);
			_context.SaveChanges();
			return RedirectToAction("Index");
		}

		// ✅ Student apna result dekhe
		[Authorize(Roles = "Student")]
		public async Task<IActionResult> ViewResult()
		{
			var user = await _userManager.GetUserAsync(User);
			var student = await _context.Students.FirstOrDefaultAsync(s => s.UserId == user.Id);

			if (student == null)
				return Content("No student record found.");

			var result = await _context.Results
									   .Include(r => r.Student)
									   .FirstOrDefaultAsync(r => r.StudentId == student.Id);

			return View(result);
		}
	}
}

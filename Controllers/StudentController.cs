using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;

public class StudentController : Controller
{
	private readonly ApplicationDbContext _context;
	private readonly UserManager<IdentityUser> _userManager; // <- add this

	public StudentController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
	{
		_context = context;
		_userManager = userManager;  // <- assign
	}

	[Authorize(Roles = "Student")]
	public async Task<IActionResult> Dashboard()
	{
		var user = await _userManager.GetUserAsync(User);
		var student = await _context.Students.FirstOrDefaultAsync(s => s.UserId == user.Id);

		if (student == null)
			return Content("No profile found for this student.");

		return View(student);
	}


	// List of Students
	[Authorize(Roles = "Admin,Teacher")]
	public IActionResult Index()
	{
		var students = _context.Students.ToList();
		return View(students);
	}

	// Add Student (GET)
	[Authorize(Roles = "Admin,Teacher")]
	public IActionResult Create()
	{
		return View();
	}

	// Add Student (POST)
	[HttpPost]
	[Authorize(Roles = "Admin,Teacher")]
	public IActionResult Create(Student student)
	{
		if (ModelState.IsValid)
		{
			_context.Students.Add(student);
			_context.SaveChanges();
			return RedirectToAction("Index");
		}
		return View(student);
	}

	// Edit Student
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

	// Delete Student
	[Authorize(Roles = "Admin")]
	public IActionResult Delete(int id)
	{
		var student = _context.Students.Find(id);
		if (student == null) return NotFound();

		_context.Students.Remove(student);
		_context.SaveChanges();
		return RedirectToAction("Index");
	}

	// View own result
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

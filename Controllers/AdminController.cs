using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Controllers
{

	[Authorize(Roles = "Admin")]
	public class AdminController : Controller
	{
		
		private readonly ApplicationDbContext _context;

		public AdminController(ApplicationDbContext context)
		{
			_context = context;
		}

		// Admin Dashboard
		public IActionResult Dashboard()
		{
			ViewBag.Role = "Admin";
			return View();
		}

		// Manage Teachers
		public IActionResult ManageTeachers()
		{
			var teachers = _context.Teachers.ToList();
			return View(teachers);
		}

		// Manage Students
		public IActionResult ManageStudents()
		{
			var students = _context.Students.ToList();
			return View(students);
		}
	}
}

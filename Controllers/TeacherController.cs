using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Controllers
{
	[Authorize(Roles = "Admin, Teacher")]
	public class TeacherController : Controller
	{
		private readonly ApplicationDbContext _context;
		private readonly UserManager<IdentityUser> _userManager;

		public TeacherController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
		{
			_context = context;
			_userManager = userManager;
		}

		// Teacher Dashboard
		public IActionResult Dashboard()
		{
			ViewBag.Role = "Teacher";
			return View();
		}

		// View all students (for simplicity, all students)
		public IActionResult ViewStudents()
		{
			var students = _context.Students.ToList();
			return View(students);
		}

		// Upload/Edit Results
		public IActionResult UploadResult()
		{
			var students = _context.Students.ToList();
			return View(students);
		}

		[HttpPost]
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
					TotalMarks = 100 // default total marks
				});
			}
			_context.SaveChanges();
			return RedirectToAction("UploadResult");
		}
	}
}

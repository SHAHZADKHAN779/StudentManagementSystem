using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace StudentManagementSystem.Controllers
{
	[Authorize(Roles = "Admin")]
	public class UserController : Controller
	{
		private readonly UserManager<IdentityUser> _userManager;

		public UserController(UserManager<IdentityUser> userManager)
		{
			_userManager = userManager;
		}

		public IActionResult Index()
		{
			var users = _userManager.Users.ToList();
			return View(users); // View me user list aur role buttons
		}

		[HttpPost]
		public async Task<IActionResult> MakeTeacher(string userId)
		{
			var user = await _userManager.FindByIdAsync(userId);
			if (user != null)
			{
				await _userManager.AddToRoleAsync(user, "Teacher");
			}
			return RedirectToAction("Index");
		}
	}

}
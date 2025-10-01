using Microsoft.AspNetCore.Identity;

namespace StudentManagementSystem.Models
{
	public class Teacher
	{
		public int Id { get; set; }
		public string Name { get; set; }

		public string Email { get; set; }
		public string Subject { get; set; }

		public string UserId { get; set; }
		public IdentityUser User { get; set; }
	}
}
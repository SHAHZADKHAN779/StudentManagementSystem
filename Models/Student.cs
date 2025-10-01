using Microsoft.AspNetCore.Identity;

namespace StudentManagementSystem.Models
{ 
public class Student
{
	public int Id { get; set; }
	public string Name { get; set; }
	public string RollNumber { get; set; }
	public string Class { get; set; }
	public DateTime DateOfBirth { get; set; }

	// Identity se link (student ka login account)
	public string UserId { get; set; }
	public IdentityUser User { get; set; }

		// Teacher ka Upload Result ke liye
		public Result Result { get; set; }
	}
}
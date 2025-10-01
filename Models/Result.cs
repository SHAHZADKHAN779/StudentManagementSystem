using StudentManagementSystem.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagementSystem.Models
{
	public class Result
	{
		public int Id { get; set; }
		public int StudentId { get; set; }
		public Student Student { get; set; }

		public string Subject { get; set; }
		public int MarksObtained { get; set; }
		public int TotalMarks { get; set; }
		public string Grade { get; set; }
	}
}
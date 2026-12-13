using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models
{
	public class Employee
	{
		public int EmployeeId { get; }
		public int DepartmentId { get; } // Afdelingen, medarbejderen hører til
		public string FirstName { get; set; }
		public string LastName { get; set; }
		public string Email { get; set; }
		public string PhoneNumber { get; set; }
		public string Position { get; set; }
		public string UserName { get; set; }

		// Constructor
		public Employee(int employeeId, int departmentId, string firstName, string lastName, string email, string phoneNumber, string position, string userName)
		{
			EmployeeId = employeeId;
			DepartmentId = departmentId;
			FirstName = firstName;
			LastName = lastName;
			Email = email;
			PhoneNumber = phoneNumber;
			Position = position;
			UserName = userName;
		}
	}
}

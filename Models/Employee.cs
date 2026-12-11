using System;
using System.Collections.Generic;
using System.Text;
using System.Security.Cryptography;

namespace Core.Models
{
	public class Employee
	{
		public int EmployeeId { get; }
		public int DepartmentId { get; } // Afdelingen, medarbejderen hører til
		public string PasswordHash { get; private set; } // Gemmer kun hashen, og den kan kun ændres via SetPassword

		public string FirstName { get; set; }
		public string LastName { get; set; }
		public string Email { get; set; }
		public string PhoneNumber { get; set; }
		public string Position { get; set; }
		public string UserName { get; set; }

		// Constructor
		public Employee(int employeeId, int departmentId, string firstName, string lastName, string email, string phoneNumber, string position, string userName, string passwordHash)
		{
			EmployeeId = employeeId;
			DepartmentId = departmentId;
			FirstName = firstName;
			LastName = lastName;
			Email = email;
			PhoneNumber = phoneNumber;
			Position = position;
			UserName = userName;
			PasswordHash = passwordHash;
		}

		private static string HashPassword(string password) // Laver en adgangskode om til en hash (SHA-256), så selve adgangskoden aldrig gemmes

		{
			byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
			return Convert.ToHexString(bytes);
		}

		public bool VerifyPassword(string password) // Tjekker om den indtastede adgangskode passer til den gemte hash. Returnerer true, hvis den gør.

		{
			return HashPassword(password) == PasswordHash;
		}

		public bool SetPassword(string password) // Gemmer en ny adgangskode som hash. Returnerer false, hvis adgangskoden er tom.

		{
			if (string.IsNullOrWhiteSpace(password))
			{
				return false;
			}

			PasswordHash = HashPassword(password);
			return true;
		}
	}
}

using System.Data;
using Core.Models;
using Microsoft.Data.SqlClient;

namespace Core.Repositories
{
	public class SqlEmployeeRepository : IEmployeeRepository
	{
		private readonly string _connectionString; // Forbindelsen, bygget ud fra det brugernavn og den kode, der blev skrevet ved login

		public SqlEmployeeRepository(string connectionString)
		{
			_connectionString = connectionString;
		}

		public Employee? GetCurrentEmployee() // Henter den medarbejder, der er logget ind
		{
			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			using SqlCommand command = new SqlCommand("usp_GetCurrentEmployee", connection);
			command.CommandType = CommandType.StoredProcedure; // Fortæller, at det er en stored procedure og ikke SQL-tekst

			using SqlDataReader reader = command.ExecuteReader();

			if (reader.Read())
			{
				return ReadEmployee(reader);
			}

			return null;
		}

		private Employee ReadEmployee(SqlDataReader reader) // Laver en række om til en Employee
		{
			return new Employee(
				(int)reader["EmployeeId"],
				(int)reader["DepartmentId"], // Kræver, at proceduren også returnerer DepartmentId
				(string)reader["EmployeeFirstName"],
				(string)reader["EmployeeLastName"],
				reader["EmployeeEmail"] as string ?? string.Empty,
				reader["EmployeePhoneNumber"] as string ?? string.Empty,
				reader["Position"] as string ?? string.Empty,
				reader["UserName"] as string ?? string.Empty);
		}
	}
}
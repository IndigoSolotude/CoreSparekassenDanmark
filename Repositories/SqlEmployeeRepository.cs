using Core.Models;
using Microsoft.Data.SqlClient;

namespace Core.Repositories
{
	public class SqlEmployeeRepository : IEmployeeRepository
	{
		private readonly string _connectionString;

		public SqlEmployeeRepository(string connectionString)
		{
			_connectionString = connectionString;
		}

		public void Add(Employee employee)
		{
			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "INSERT INTO Employee (DepartmentId, FirstName, LastName, Email, " +
						 "PhoneNumber, Position, UserName, PasswordHash) " +
						 "VALUES (@departmentId, @firstName, @lastName, @email, " +
						 "@phoneNumber, @position, @userName, @passwordHash)";

			using SqlCommand command = new SqlCommand(sql, connection);
			command.Parameters.AddWithValue("@departmentId", employee.DepartmentId);
			command.Parameters.AddWithValue("@firstName", employee.FirstName);
			command.Parameters.AddWithValue("@lastName", employee.LastName);
			command.Parameters.AddWithValue("@email", employee.Email);
			command.Parameters.AddWithValue("@phoneNumber", employee.PhoneNumber);
			command.Parameters.AddWithValue("@position", employee.Position);
			command.Parameters.AddWithValue("@userName", employee.UserName);
			command.Parameters.AddWithValue("@passwordHash", employee.PasswordHash);

			command.ExecuteNonQuery();
		}

		public Employee? GetById(int id)
		{
			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "SELECT EmployeeId, DepartmentId, FirstName, LastName, Email, " +
						 "PhoneNumber, Position, UserName, PasswordHash " +
						 "FROM Employee WHERE EmployeeId = @id";

			using SqlCommand command = new SqlCommand(sql, connection);
			command.Parameters.AddWithValue("@id", id);

			using SqlDataReader reader = command.ExecuteReader();

			if (reader.Read())
			{
				return ReadEmployee(reader);
			}

			return null;
		}

		public Employee? GetByUsername(string username)
		{
			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "SELECT EmployeeId, DepartmentId, FirstName, LastName, Email, " +
						 "PhoneNumber, Position, UserName, PasswordHash " +
						 "FROM Employee WHERE UserName = @username";

			using SqlCommand command = new SqlCommand(sql, connection);
			command.Parameters.AddWithValue("@username", username);

			using SqlDataReader reader = command.ExecuteReader();

			if (reader.Read())
			{
				return ReadEmployee(reader);
			}

			return null;
		}

		public List<Employee> GetAll()
		{
			List<Employee> employees = new List<Employee>();

			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "SELECT EmployeeId, DepartmentId, FirstName, LastName, Email, " +
						 "PhoneNumber, Position, UserName, PasswordHash " +
						 "FROM Employee";

			using SqlCommand command = new SqlCommand(sql, connection);
			using SqlDataReader reader = command.ExecuteReader();

			while (reader.Read())
			{
				employees.Add(ReadEmployee(reader));
			}

			return employees;
		}

		public void Update(Employee employee)
		{
			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "UPDATE Employee SET DepartmentId = @departmentId, " +
						 "FirstName = @firstName, LastName = @lastName, Email = @email, " +
						 "PhoneNumber = @phoneNumber, Position = @position, " +
						 "UserName = @userName, PasswordHash = @passwordHash " +
						 "WHERE EmployeeId = @employeeId";

			using SqlCommand command = new SqlCommand(sql, connection);
			command.Parameters.AddWithValue("@employeeId", employee.EmployeeId);
			command.Parameters.AddWithValue("@departmentId", employee.DepartmentId);
			command.Parameters.AddWithValue("@firstName", employee.FirstName);
			command.Parameters.AddWithValue("@lastName", employee.LastName);
			command.Parameters.AddWithValue("@email", employee.Email);
			command.Parameters.AddWithValue("@phoneNumber", employee.PhoneNumber);
			command.Parameters.AddWithValue("@position", employee.Position);
			command.Parameters.AddWithValue("@userName", employee.UserName);
			command.Parameters.AddWithValue("@passwordHash", employee.PasswordHash);

			command.ExecuteNonQuery();
		}

		public void Delete(int id)
		{
			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "DELETE FROM Employee WHERE EmployeeId = @id";

			using SqlCommand command = new SqlCommand(sql, connection);
			command.Parameters.AddWithValue("@id", id);

			command.ExecuteNonQuery();
		}

		private Employee ReadEmployee(SqlDataReader reader)
		{
			return new Employee(
				(int)reader["EmployeeId"],
				(int)reader["DepartmentId"],
				(string)reader["FirstName"],
				(string)reader["LastName"],
				reader["Email"] as string ?? string.Empty,
				reader["PhoneNumber"] as string ?? string.Empty,
				reader["Position"] as string ?? string.Empty,
				reader["UserName"] as string ?? string.Empty,
				(string)reader["PasswordHash"]);
		}
	}
}
using System;
using System.Collections.Generic;
using System.Text;
using Core.Models;
using Microsoft.Data.SqlClient;

namespace Core.Repositories
{
	public class SqlCaseRepository : ICaseRepository
	{
		private readonly string _connectionString;

		private const string SelectColumns =
			"CaseId, CustomerId, EmployeeId, CaseType, CaseName, Description, Notes, " +
			"CreationDate, UpdatedDate, Status, AssignedDepartment, DueDate";

		public SqlCaseRepository(string connectionString)
		{
			_connectionString = connectionString;
		}

		public void Add(Case customerCase)
		{
			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "INSERT INTO [Case] (CustomerId, EmployeeId, CaseType, CaseName, Description, Notes, " +
						 "CreationDate, UpdatedDate, Status, AssignedDepartment, DueDate) " +
						 "VALUES (@customerId, @employeeId, @caseType, @caseName, @description, @notes, " +
						 "@creationDate, @updatedDate, @status, @assignedDepartment, @dueDate)";

			using SqlCommand command = new SqlCommand(sql, connection);
			AddParameters(command, customerCase);

			command.ExecuteNonQuery();
		}

		public Case? GetById(int id)
		{
			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "SELECT " + SelectColumns + " FROM [Case] WHERE CaseId = @id";

			using SqlCommand command = new SqlCommand(sql, connection);
			command.Parameters.AddWithValue("@id", id);

			using SqlDataReader reader = command.ExecuteReader();

			if (reader.Read())
			{
				return ReadCase(reader);
			}

			return null;
		}

		public List<Case> GetByCustomerId(int customerId)
		{
			List<Case> cases = new List<Case>();

			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "SELECT " + SelectColumns + " FROM [Case] " +
						 "WHERE CustomerId = @customerId ORDER BY CreationDate DESC";

			using SqlCommand command = new SqlCommand(sql, connection);
			command.Parameters.AddWithValue("@customerId", customerId);

			using SqlDataReader reader = command.ExecuteReader();

			while (reader.Read())
			{
				cases.Add(ReadCase(reader));
			}

			return cases;
		}

		public List<Case> GetAll()
		{
			List<Case> cases = new List<Case>();

			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "SELECT " + SelectColumns + " FROM [Case] ORDER BY CreationDate DESC";

			using SqlCommand command = new SqlCommand(sql, connection);
			using SqlDataReader reader = command.ExecuteReader();

			while (reader.Read())
			{
				cases.Add(ReadCase(reader));
			}

			return cases;
		}

		public void Update(Case customerCase)
		{
			customerCase.UpdatedDate = DateTime.Now;

			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			// CustomerId og CreationDate ændres ikke her
			string sql = "UPDATE [Case] SET EmployeeId = @employeeId, CaseType = @caseType, " +
						 "CaseName = @caseName, Description = @description, Notes = @notes, " +
						 "UpdatedDate = @updatedDate, Status = @status, " +
						 "AssignedDepartment = @assignedDepartment, DueDate = @dueDate " +
						 "WHERE CaseId = @caseId";

			using SqlCommand command = new SqlCommand(sql, connection);
			AddParameters(command, customerCase);
			command.Parameters.AddWithValue("@caseId", customerCase.CaseId);

			command.ExecuteNonQuery();
		}

		public void Delete(int id)
		{
			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "DELETE FROM [Case] WHERE CaseId = @id";

			using SqlCommand command = new SqlCommand(sql, connection);
			command.Parameters.AddWithValue("@id", id);

			command.ExecuteNonQuery();
		}

		private static void AddParameters(SqlCommand command, Case customerCase)
		{
			command.Parameters.AddWithValue("@customerId", customerCase.CustomerId);
			command.Parameters.AddWithValue("@employeeId", customerCase.EmployeeId);
			command.Parameters.AddWithValue("@caseType", customerCase.CaseType);
			command.Parameters.AddWithValue("@caseName", customerCase.CaseName);
			command.Parameters.AddWithValue("@description", customerCase.Description);
			command.Parameters.AddWithValue("@notes", customerCase.Notes);
			command.Parameters.AddWithValue("@creationDate", customerCase.CreationDate);
			command.Parameters.AddWithValue("@updatedDate", (object?)customerCase.UpdatedDate ?? DBNull.Value);
			command.Parameters.AddWithValue("@status", customerCase.Status);
			command.Parameters.AddWithValue("@assignedDepartment", (object?)customerCase.AssignedDepartment?.ToString() ?? DBNull.Value);
			command.Parameters.AddWithValue("@dueDate", (object?)customerCase.DueDate ?? DBNull.Value);
		}

		private static Case ReadCase(SqlDataReader reader)
		{
			string? departmentText = reader["AssignedDepartment"] as string;
			AssignedDepartment? assignedDepartment = null;

			if (departmentText != null)
			{
				assignedDepartment = Enum.Parse<AssignedDepartment>(departmentText);
			}

			return new Case(
				(int)reader["CaseId"],
				(int)reader["CustomerId"],
				(int)reader["EmployeeId"],
				(string)reader["CaseType"],
				(string)reader["CaseName"],
				reader["Description"] as string ?? string.Empty,
				reader["Notes"] as string ?? string.Empty,
				(DateTime)reader["CreationDate"],
				reader["UpdatedDate"] as DateTime?,
				(string)reader["Status"],
				assignedDepartment,
				reader["DueDate"] as DateTime?);
		}
	}
}

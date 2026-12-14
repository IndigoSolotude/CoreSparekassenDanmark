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
		"CaseId, CustomerId, EmployeeId, CaseName, CaseDescription, CaseNotes, " +
		"CaseCreationDate, CaseUpdatedDate, CaseStatus, CaseAssignedDepartment, CaseDueDate";

		public SqlCaseRepository(string connectionString)
		{
			_connectionString = connectionString;
		}

		public void Add(Case customerCase)
		{
			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "INSERT INTO [Case] (CustomerId, EmployeeId, CaseName, CaseDescription, CaseNotes, " +
			 "CaseCreationDate, CaseUpdatedDate, CaseStatus, CaseAssignedDepartment, CaseDueDate) " +
			 "VALUES (@customerId, @employeeId, @caseName, @description, @notes, " +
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
						"WHERE CustomerId = @customerId ORDER BY CaseCreationDate DESC";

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

			string sql = "SELECT " + SelectColumns + " FROM [Case] ORDER BY CaseCreationDate DESC";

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
			string sql = "UPDATE [Case] SET EmployeeId = @employeeId, " +
						 "CaseName = @caseName, CaseDescription = @description, CaseNotes = @notes, " +
						 "CaseUpdatedDate = @updatedDate, CaseStatus = @status, " +
						 "CaseAssignedDepartment = @assignedDepartment, CaseDueDate = @dueDate " +
						 "WHERE CaseId = @caseId";

			using SqlCommand command = new SqlCommand(sql, connection);
			AddParameters(command, customerCase);
			command.Parameters.AddWithValue("@caseId", customerCase.CaseId);

			command.ExecuteNonQuery();
		}

		private static void AddParameters(SqlCommand command, Case customerCase)
		{
			command.Parameters.AddWithValue("@customerId", customerCase.CustomerId);
			command.Parameters.AddWithValue("@employeeId", customerCase.EmployeeId);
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
			string? departmentText = reader["CaseAssignedDepartment"] as string; AssignedDepartment? assignedDepartment = null;

			if (departmentText != null)
			{
				assignedDepartment = Enum.Parse<AssignedDepartment>(departmentText);
			}

			return new Case(
			(int)reader["CaseId"],
			(int)reader["CustomerId"],
			(int)reader["EmployeeId"],
			(string)reader["CaseName"],
			reader["CaseDescription"] as string ?? string.Empty,
			reader["CaseNotes"] as string ?? string.Empty,
			(DateTime)reader["CaseCreationDate"],
			reader["CaseUpdatedDate"] as DateTime?,
			(string)reader["CaseStatus"],
			assignedDepartment,
			reader["CaseDueDate"] as DateTime?);
		}
	}
}

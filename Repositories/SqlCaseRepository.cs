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
		private readonly bool _isTrainee; // Er den indloggede en praktikant? Så må vi kun læse grundoplysninger

		private const string SelectColumns =
		"CaseId, CustomerId, EmployeeId, CaseName, CaseDescription, CaseNotes, " +
		"CaseCreationDate, CaseUpdatedDate, CaseStatus, CaseAssignedDepartment, CaseDueDate";

		public SqlCaseRepository(string connectionString, bool isTrainee)
		{
			_connectionString = connectionString;
			_isTrainee = isTrainee;
		}

		public void Add(Case customerCase)
		{
			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "INSERT INTO [Case] (CustomerId, EmployeeId, CaseName, CaseDescription, CaseNotes, " +   // Oprettelses- og opdateringsdato kommer fra Databasen
			"CaseStatus, CaseAssignedDepartment, CaseDueDate) " +
			"VALUES (@customerId, @employeeId, @caseName, @description, @notes, " +
			"@status, @assignedDepartment, @dueDate)";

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

			if (_isTrainee)
			{
				sql = "SELECT CaseId, CustomerId, CaseName, CaseStatus, CaseAssignedDepartment, CaseCreationDate, CaseUpdatedDate, CaseDueDate " +
					  "FROM vw_CaseBasic WHERE CustomerId = @customerId ORDER BY CaseCreationDate DESC"; // Praktikanten må kun læse viewet
			}

			using SqlCommand command = new SqlCommand(sql, connection);
			command.Parameters.AddWithValue("@customerId", customerId);

			using SqlDataReader reader = command.ExecuteReader();

			while (reader.Read())
			{
				if (_isTrainee)
				{
					cases.Add(ReadCaseBasic(reader)); // Kortere læsning til praktikanten
				}
				else
				{
					cases.Add(ReadCase(reader));
				}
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

			// CustomerId og CreationDate ændres ikke her - UpdatedDate sættes til nu
			string sql = "UPDATE [Case] SET EmployeeId = @employeeId, " +
						 "CaseName = @caseName, CaseDescription = @description, CaseNotes = @notes, " +
						 "CaseStatus = @status, CaseUpdatedDate = SYSDATETIME(), " +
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

		private static Case ReadCaseBasic(SqlDataReader reader) // Til praktikanten: Kun kundens grundoplysningerne fra viewet. Resten er tomt
		{
			string? departmentText = reader["CaseAssignedDepartment"] as string; AssignedDepartment? assignedDepartment = null;

			if (departmentText != null)
			{
				assignedDepartment = Enum.Parse<AssignedDepartment>(departmentText);
			}

			return new Case(
			(int)reader["CaseId"],
			(int)reader["CustomerId"],
			0, // Medarbejderen vises ikke for praktikanten
			(string)reader["CaseName"],
			string.Empty, // Beskrivelse
			string.Empty, // Noter
			(DateTime)reader["CaseCreationDate"],
			reader["CaseUpdatedDate"] as DateTime?,
			(string)reader["CaseStatus"],
			assignedDepartment,
			reader["CaseDueDate"] as DateTime?);
		}
	}
}

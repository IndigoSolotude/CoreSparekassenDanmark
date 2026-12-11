using System;
using System.Collections.Generic;
using System.Text;
using Core.Models;
using Microsoft.Data.SqlClient;

namespace Core.Repositories
{
	public class SqlDepartmentRepository : IDepartmentRepository
	{
		private readonly string _connectionString;

		private const string SelectColumns =
			"DepartmentId, InformationLibraryId, DepartmentName, DepartmentAddress, " +
			"DepartmentPostalCode, DepartmentCity, DepartmentPhoneNumber, DepartmentEmail";

		public SqlDepartmentRepository(string connectionString)
		{
			_connectionString = connectionString;
		}

		public Department? GetById(int id)
		{
			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "SELECT " + SelectColumns +
						 " FROM Department WHERE DepartmentId = @id";

			using SqlCommand command = new SqlCommand(sql, connection);
			command.Parameters.AddWithValue("@id", id);

			using SqlDataReader reader = command.ExecuteReader();

			if (reader.Read())
			{
				return ReadDepartment(reader);
			}

			return null;
		}

		public List<Department> GetAll()
		{
			List<Department> departments = new List<Department>();

			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "SELECT " + SelectColumns + " FROM Department";

			using SqlCommand command = new SqlCommand(sql, connection);
			using SqlDataReader reader = command.ExecuteReader();

			while (reader.Read())
			{
				departments.Add(ReadDepartment(reader));
			}

			return departments;
		}

		private static Department ReadDepartment(SqlDataReader reader)
		{
			return new Department(
				(int)reader["DepartmentId"],
				(int)reader["InformationLibraryId"],
				(string)reader["DepartmentName"],
				(string)reader["DepartmentAddress"],
				(string)reader["DepartmentPostalCode"],
				(string)reader["DepartmentCity"],
				(string)reader["DepartmentPhoneNumber"],
				(string)reader["DepartmentEmail"]);
		}
	}
}

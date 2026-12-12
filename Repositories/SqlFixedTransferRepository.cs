using System;
using System.Collections.Generic;
using System.Text;
using Core.Models;
using Microsoft.Data.SqlClient;

namespace Core.Repositories
{
	public class SqlFixedTransferRepository : IFixedTransferRepository
	{
		private readonly string _connectionString;

		private const string SelectColumns =
			"FixedTransferId, EmployeeId, DebitAccountId, CreditAccountId, TransactionAmount, [Interval], " +
			"StartDate, EndDate, Description, Status, RecipientName";

		public SqlFixedTransferRepository(string connectionString)
		{
			_connectionString = connectionString;
		}

		public void Add(FixedTransfer fixedTransfer)
		{
			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "INSERT INTO FixedTransfer (EmployeeId, DebitAccountId, CreditAccountId, TransactionAmount, [Interval], " +
						 "StartDate, EndDate, Description, Status, RecipientName) " +
						 "VALUES (@employeeId, @debitAccountId, @creditAccountId, @amount, @interval, " +
						 "@startDate, @endDate, @description, @status, @recipientName)";

			using SqlCommand command = new SqlCommand(sql, connection);
			AddParameters(command, fixedTransfer);

			command.ExecuteNonQuery();
		}

		public FixedTransfer? GetById(int id)
		{
			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "SELECT " + SelectColumns + " FROM FixedTransfer WHERE FixedTransferId = @id";

			using SqlCommand command = new SqlCommand(sql, connection);
			command.Parameters.AddWithValue("@id", id);

			using SqlDataReader reader = command.ExecuteReader();

			if (reader.Read())
			{
				return ReadFixedTransfer(reader);
			}

			return null;
		}

		public List<FixedTransfer> GetByAccountId(int accountId)
		{
			List<FixedTransfer> fixedTransfers = new List<FixedTransfer>();

			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "SELECT " + SelectColumns + " FROM FixedTransfer " +
						 "WHERE DebitAccountId = @accountId ORDER BY StartDate";

			using SqlCommand command = new SqlCommand(sql, connection);
			command.Parameters.AddWithValue("@accountId", accountId);

			using SqlDataReader reader = command.ExecuteReader();

			while (reader.Read())
			{
				fixedTransfers.Add(ReadFixedTransfer(reader));
			}

			return fixedTransfers;
		}

		public List<FixedTransfer> GetAll()
		{
			List<FixedTransfer> fixedTransfers = new List<FixedTransfer>();

			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "SELECT " + SelectColumns + " FROM FixedTransfer";

			using SqlCommand command = new SqlCommand(sql, connection);
			using SqlDataReader reader = command.ExecuteReader();

			while (reader.Read())
			{
				fixedTransfers.Add(ReadFixedTransfer(reader));
			}

			return fixedTransfers;
		}

		public void Update(FixedTransfer fixedTransfer)
		{
			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "UPDATE FixedTransfer SET TransactionAmount = @amount, [Interval] = @interval, " + // Konti, altså debit/credit account samt EmployeeId ændres ikke her
						 "StartDate = @startDate, EndDate = @endDate, Description = @description, " +
						 "Status = @status, RecipientName = @recipientName " +
						 "WHERE FixedTransferId = @fixedTransferId";

			using SqlCommand command = new SqlCommand(sql, connection);
			AddParameters(command, fixedTransfer);
			command.Parameters.AddWithValue("@fixedTransferId", fixedTransfer.FixedTransferId);

			command.ExecuteNonQuery();
		}

		public void Delete(int id)
		{
			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "DELETE FROM FixedTransfer WHERE FixedTransferId = @id";

			using SqlCommand command = new SqlCommand(sql, connection);
			command.Parameters.AddWithValue("@id", id);

			command.ExecuteNonQuery();
		}

		private static void AddParameters(SqlCommand command, FixedTransfer fixedTransfer)
		{
			command.Parameters.AddWithValue("@employeeId", fixedTransfer.EmployeeId);
			command.Parameters.AddWithValue("@debitAccountId", fixedTransfer.DebitAccountId);
			command.Parameters.AddWithValue("@creditAccountId", fixedTransfer.CreditAccountId);
			command.Parameters.AddWithValue("@amount", fixedTransfer.Amount);
			command.Parameters.AddWithValue("@interval", fixedTransfer.Interval.ToString());
			command.Parameters.AddWithValue("@startDate", fixedTransfer.StartDate);
			command.Parameters.AddWithValue("@endDate", fixedTransfer.EndDate);
			command.Parameters.AddWithValue("@description", fixedTransfer.Description);
			command.Parameters.AddWithValue("@status", fixedTransfer.Status);
			command.Parameters.AddWithValue("@recipientName", fixedTransfer.RecipientName);
		}

		private static FixedTransfer ReadFixedTransfer(SqlDataReader reader)
		{
			return new FixedTransfer(
				(int)reader["FixedTransferId"],
				(int)reader["EmployeeId"],
				(int)reader["DebitAccountId"],
				(int)reader["CreditAccountId"],
				(decimal)reader["TransactionAmount"],
				Enum.Parse<TransactionInterval>((string)reader["Interval"]),
				(DateTime)reader["StartDate"],
				(DateTime)reader["EndDate"],
				reader["Description"] as string ?? string.Empty,
				(string)reader["Status"],
				(string)reader["RecipientName"]);
		}
	}
}

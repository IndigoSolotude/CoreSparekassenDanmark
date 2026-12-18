using System;
using System.Collections.Generic;
using System.Text;
using Core.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Core.Repositories
{
	public class SqlFixedTransferRepository : IFixedTransferRepository
	{
		private readonly string _connectionString;

		private const string SelectColumns =
			"FixedTransferId, EmployeeId, FixedTransferDebitAccountId, FixedTransferCreditAccountId, FixedTransferAmount, FixedTransferInterval, " +
			"FixedTransferStartDate, FixedTransferEndDate, FixedTransferDescription, FixedTransferStatus, FixedTransferRecipientName";

		public SqlFixedTransferRepository(string connectionString)
		{
			_connectionString = connectionString;
		}
		public void Add(FixedTransfer fixedTransfer) // Opretter aftalen. Proceduren flytter ingen penge og sætter selv medarbejder og status 'Active'
		{
			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			using SqlCommand command = new SqlCommand("usp_CreateFixedTransfer", connection);
			command.CommandType = CommandType.StoredProcedure; // Fortæller, at det er en stored procedure og ikke SQL-tekst

			command.Parameters.AddWithValue("@DebitAccountId", fixedTransfer.FixedTransferDebitAccountId); // Navnene skal være de samme som i proceduren
			command.Parameters.AddWithValue("@CreditAccountId", fixedTransfer.FixedTransferCreditAccountId);
			command.Parameters.AddWithValue("@Amount", fixedTransfer.FixedTransferAmount);
			command.Parameters.AddWithValue("@Interval", fixedTransfer.FixedTransferInterval.ToString());
			command.Parameters.AddWithValue("@StartDate", fixedTransfer.FixedTransferStartDate);
			command.Parameters.AddWithValue("@EndDate", fixedTransfer.FixedTransferEndDate);
			command.Parameters.AddWithValue("@RecipientName", fixedTransfer.FixedTransferRecipientName);
			command.Parameters.AddWithValue("@Description", fixedTransfer.FixedTransferDescription);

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
						 "WHERE FixedTransferDebitAccountId = @accountId ORDER BY FixedTransferStartDate";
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

			string sql = "UPDATE FixedTransfer SET FixedTransferAmount = @amount, FixedTransferInterval = @interval, " + // Konto altså debit og credit account samt EmployeeId ændres ikke her
			 "FixedTransferStartDate = @startDate, FixedTransferEndDate = @endDate, FixedTransferDescription = @description, " +
			 "FixedTransferStatus = @status, FixedTransferRecipientName = @recipientName " +
			 "WHERE FixedTransferId = @fixedTransferId";

			using SqlCommand command = new SqlCommand(sql, connection);
			AddParameters(command, fixedTransfer);
			command.Parameters.AddWithValue("@fixedTransferId", fixedTransfer.FixedTransferId);

			command.ExecuteNonQuery();
		}

		private static void AddParameters(SqlCommand command, FixedTransfer fixedTransfer)
		{
			command.Parameters.AddWithValue("@employeeId", fixedTransfer.EmployeeId);
			command.Parameters.AddWithValue("@debitAccountId", fixedTransfer.FixedTransferDebitAccountId);
			command.Parameters.AddWithValue("@creditAccountId", fixedTransfer.FixedTransferCreditAccountId);
			command.Parameters.AddWithValue("@amount", fixedTransfer.FixedTransferAmount);
			command.Parameters.AddWithValue("@interval", fixedTransfer.FixedTransferInterval.ToString());
			command.Parameters.AddWithValue("@startDate", fixedTransfer.FixedTransferStartDate);
			command.Parameters.AddWithValue("@endDate", fixedTransfer.FixedTransferEndDate);
			command.Parameters.AddWithValue("@description", fixedTransfer.FixedTransferDescription);
			command.Parameters.AddWithValue("@status", fixedTransfer.FixedTransferStatus.ToString()); // Enum-værdien bliver til tekst fx "Active"
			command.Parameters.AddWithValue("@recipientName", fixedTransfer.FixedTransferRecipientName);
		}

		private static FixedTransfer ReadFixedTransfer(SqlDataReader reader)
		{
			return new FixedTransfer(
			(int)reader["FixedTransferId"],
			(int)reader["EmployeeId"],
			(int)reader["FixedTransferDebitAccountId"],
			(int)reader["FixedTransferCreditAccountId"],
			(decimal)reader["FixedTransferAmount"],
			Enum.Parse<FixedTransferInterval>((string)reader["FixedTransferInterval"]),
			(DateTime)reader["FixedTransferStartDate"],
			(DateTime)reader["FixedTransferEndDate"],
			reader["FixedTransferDescription"] as string ?? string.Empty,
			Enum.Parse<FixedTransferStatus>((string)reader["FixedTransferStatus"]),
			(string)reader["FixedTransferRecipientName"]);
		}
	}
}

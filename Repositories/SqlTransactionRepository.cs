using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Core.Models;
using Microsoft.Data.SqlClient;

namespace Core.Repositories
{
	public class SqlTransactionRepository : ITransactionRepository
	{
		private readonly string _connectionString;

		private const string SelectColumns =
		"TransactionId, EmployeeId, TransactionDebitAccountId, TransactionCreditAccountId, " +
		"TransactionType, TransactionDate, TransactionAmount, TransactionReference";

		public SqlTransactionRepository(string connectionString)
		{
			_connectionString = connectionString;
		}

		public void Add(Transaction transaction) // Opretter en overførsel. Proceduren flytter pengene og gemmer overførslen
		{
			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			using SqlCommand command = new SqlCommand("usp_CreateTransaction", connection);
			command.CommandType = CommandType.StoredProcedure; // Fortæller, at det er en stored procedure og ikke SQL-tekst

			command.Parameters.AddWithValue("@DebitAccountId", transaction.TransactionDebitAccountId); // Navnene skal være de samme som i proceduren
			command.Parameters.AddWithValue("@CreditAccountId", transaction.TransactionCreditAccountId);
			command.Parameters.AddWithValue("@Amount", transaction.TransactionAmount);
			command.Parameters.AddWithValue("@TransactionType", transaction.TransactionType.ToString());
			command.Parameters.AddWithValue("@Reference", transaction.TransactionReference);

			command.ExecuteNonQuery();
		}

		public Transaction? GetById(int id)
		{
			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "SELECT " + SelectColumns + " FROM [Transaction] WHERE TransactionId = @id";

			using SqlCommand command = new SqlCommand(sql, connection);
			command.Parameters.AddWithValue("@id", id);

			using SqlDataReader reader = command.ExecuteReader();

			if (reader.Read())
			{
				return ReadTransaction(reader);
			}

			return null;
		}

		public List<Transaction> GetByAccountId(int accountId)
		{
			List<Transaction> transactions = new List<Transaction>();

			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "SELECT " + SelectColumns + " FROM [Transaction] " +
			 "WHERE TransactionDebitAccountId = @accountId OR TransactionCreditAccountId = @accountId " +
			 "ORDER BY TransactionDate DESC";

			using SqlCommand command = new SqlCommand(sql, connection);
			command.Parameters.AddWithValue("@accountId", accountId);

			using SqlDataReader reader = command.ExecuteReader();

			while (reader.Read())
			{
				transactions.Add(ReadTransaction(reader));
			}

			return transactions;
		}

		public List<Transaction> GetAll()
		{
			List<Transaction> transactions = new List<Transaction>();

			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "SELECT " + SelectColumns + " FROM [Transaction] ORDER BY TransactionDate DESC";

			using SqlCommand command = new SqlCommand(sql, connection);
			using SqlDataReader reader = command.ExecuteReader();

			while (reader.Read())
			{
				transactions.Add(ReadTransaction(reader));
			}

			return transactions;
		}


		private static Transaction ReadTransaction(SqlDataReader reader)
		{
			return new Transaction(
			(int)reader["TransactionId"],
			(int)reader["EmployeeId"],
			(int)reader["TransactionDebitAccountId"],
			(int)reader["TransactionCreditAccountId"],
			Enum.Parse<TransactionType>((string)reader["TransactionType"]),
			(DateTime)reader["TransactionDate"],
			(decimal)reader["TransactionAmount"],
			reader["TransactionReference"] as string ?? string.Empty);
		}
	}
}

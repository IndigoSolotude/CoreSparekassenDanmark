using System;
using System.Collections.Generic;
using System.Text;
using Core.Models;
using Microsoft.Data.SqlClient;

namespace Core.Repositories
{
	public class SqlTransactionRepository : ITransactionRepository
	{
		private readonly string _connectionString;

		private const string SelectColumns =
			"TransactionId, FixedTransferId, DebitAccountId, CreditAccountId, IsFixedTransfer, " +
			"TransactionType, TransactionStatus, TransactionDate, TransactionAmount, Reference";

		public SqlTransactionRepository(string connectionString)
		{
			_connectionString = connectionString;
		}

		public void Add(Transaction transaction)
		{
			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "INSERT INTO [Transaction] (FixedTransferId, DebitAccountId, CreditAccountId, " +
						 "IsFixedTransfer, TransactionType, TransactionStatus, TransactionDate, " +
						 "TransactionAmount, Reference) " +
						 "VALUES (@fixedTransferId, @debitAccountId, @creditAccountId, " +
						 "@isFixedTransfer, @transactionType, @transactionStatus, @transactionDate, " +
						 "@transactionAmount, @reference)";

			using SqlCommand command = new SqlCommand(sql, connection);
			AddParameters(command, transaction);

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
						 "WHERE DebitAccountId = @accountId OR CreditAccountId = @accountId " +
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

		public void Update(Transaction transaction)
		{
			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			// Kun status ændres på en eksisterende transaktion
			string sql = "UPDATE [Transaction] SET TransactionStatus = @transactionStatus " +
						 "WHERE TransactionId = @transactionId";

			using SqlCommand command = new SqlCommand(sql, connection);
			command.Parameters.AddWithValue("@transactionStatus", transaction.TransactionStatus.ToString());
			command.Parameters.AddWithValue("@transactionId", transaction.TransactionId);

			command.ExecuteNonQuery();
		}

		public void Delete(int id)
		{
			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "DELETE FROM [Transaction] WHERE TransactionId = @id";

			using SqlCommand command = new SqlCommand(sql, connection);
			command.Parameters.AddWithValue("@id", id);

			command.ExecuteNonQuery();
		}

		private static void AddParameters(SqlCommand command, Transaction transaction)
		{
			command.Parameters.AddWithValue("@fixedTransferId", (object?)transaction.FixedTransferId ?? DBNull.Value);
			command.Parameters.AddWithValue("@debitAccountId", transaction.DebitAccountId);
			command.Parameters.AddWithValue("@creditAccountId", transaction.CreditAccountId);
			command.Parameters.AddWithValue("@isFixedTransfer", transaction.IsFixedTransfer);
			command.Parameters.AddWithValue("@transactionType", transaction.TransactionType.ToString());
			command.Parameters.AddWithValue("@transactionStatus", transaction.TransactionStatus.ToString());
			command.Parameters.AddWithValue("@transactionDate", transaction.TransactionDate);
			command.Parameters.AddWithValue("@transactionAmount", transaction.TransactionAmount);
			command.Parameters.AddWithValue("@reference", transaction.Reference);
		}

		private static Transaction ReadTransaction(SqlDataReader reader)
		{
			return new Transaction(
				(int)reader["TransactionId"],
				reader["FixedTransferId"] as int?,
				(int)reader["DebitAccountId"],
				(int)reader["CreditAccountId"],
				(bool)reader["IsFixedTransfer"],
				Enum.Parse<TransactionType>((string)reader["TransactionType"]),
				Enum.Parse<TransactionStatus>((string)reader["TransactionStatus"]),
				(DateTime)reader["TransactionDate"],
				(decimal)reader["TransactionAmount"],
				reader["Reference"] as string ?? string.Empty);
		}
	}
}

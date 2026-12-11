using System;
using System.Collections.Generic;
using System.Text;
using Core.Models;
using Microsoft.Data.SqlClient;

namespace Core.Repositories
{
	public class SqlAccountRepository : IAccountRepository
	{
		private readonly string _connectionString;

		private const string SelectColumns =
			"AccountId, CustomerId, AccountNumber, RegistrationNumber, AccountName, " +
			"AccountType, Balance, InterestRate, CreatedDate, AccountStatus";

		public SqlAccountRepository(string connectionString)
		{
			_connectionString = connectionString;
		}

		public void Add(Account account)
		{
			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "INSERT INTO Account (CustomerId, AccountNumber, RegistrationNumber, " +
						 "AccountName, AccountType, Balance, InterestRate, CreatedDate, AccountStatus) " +
						 "VALUES (@customerId, @accountNumber, @registrationNumber, @accountName, " +
						 "@accountType, @balance, @interestRate, @createdDate, @accountStatus)";

			using SqlCommand command = new SqlCommand(sql, connection);
			AddParameters(command, account);

			command.ExecuteNonQuery();
		}

		public Account? GetById(int id)
		{
			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "SELECT " + SelectColumns + " FROM Account WHERE AccountId = @id";

			using SqlCommand command = new SqlCommand(sql, connection);
			command.Parameters.AddWithValue("@id", id);

			using SqlDataReader reader = command.ExecuteReader();

			if (reader.Read())
			{
				return ReadAccount(reader);
			}

			return null;
		}

		public List<Account> GetByCustomerId(int customerId)
		{
			List<Account> accounts = new List<Account>();

			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "SELECT " + SelectColumns + " FROM Account WHERE CustomerId = @customerId";

			using SqlCommand command = new SqlCommand(sql, connection);
			command.Parameters.AddWithValue("@customerId", customerId);

			using SqlDataReader reader = command.ExecuteReader();

			while (reader.Read())
			{
				accounts.Add(ReadAccount(reader));
			}

			return accounts;
		}

		public Account? GetByAccountNumber(string accountNumber)
		{
			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "SELECT " + SelectColumns + " FROM Account WHERE AccountNumber = @accountNumber";

			using SqlCommand command = new SqlCommand(sql, connection);
			command.Parameters.AddWithValue("@accountNumber", accountNumber);

			using SqlDataReader reader = command.ExecuteReader();

			if (reader.Read())
			{
				return ReadAccount(reader);
			}

			return null;
		}

		public List<Account> GetAll()
		{
			List<Account> accounts = new List<Account>();

			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "SELECT " + SelectColumns + " FROM Account";

			using SqlCommand command = new SqlCommand(sql, connection);
			using SqlDataReader reader = command.ExecuteReader();

			while (reader.Read())
			{
				accounts.Add(ReadAccount(reader));
			}

			return accounts;
		}

		public void Update(Account account)
		{
			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			// CustomerId, Balance og CreatedDate ændres ikke her
			string sql = "UPDATE Account SET AccountNumber = @accountNumber, " +
						 "RegistrationNumber = @registrationNumber, AccountName = @accountName, " +
						 "AccountType = @accountType, InterestRate = @interestRate, " +
						 "AccountStatus = @accountStatus " +
						 "WHERE AccountId = @accountId";

			using SqlCommand command = new SqlCommand(sql, connection);
			AddParameters(command, account);
			command.Parameters.AddWithValue("@accountId", account.AccountId);

			command.ExecuteNonQuery();
		}

		public void Delete(int id)
		{
			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "DELETE FROM Account WHERE AccountId = @id";

			using SqlCommand command = new SqlCommand(sql, connection);
			command.Parameters.AddWithValue("@id", id);

			command.ExecuteNonQuery();
		}

		private static void AddParameters(SqlCommand command, Account account)
		{
			command.Parameters.AddWithValue("@customerId", account.CustomerId);
			command.Parameters.AddWithValue("@accountNumber", account.AccountNumber);
			command.Parameters.AddWithValue("@registrationNumber", account.RegistrationNumber);
			command.Parameters.AddWithValue("@accountName", account.AccountName);
			command.Parameters.AddWithValue("@accountType", account.AccountType);
			command.Parameters.AddWithValue("@balance", account.Balance);
			command.Parameters.AddWithValue("@interestRate", account.InterestRate);
			command.Parameters.AddWithValue("@createdDate", account.CreatedDate);
			command.Parameters.AddWithValue("@accountStatus", account.AccountStatus);
		}

		private static Account ReadAccount(SqlDataReader reader)
		{
			return new Account(
				(int)reader["AccountId"],
				(int)reader["CustomerId"],
				(string)reader["AccountNumber"],
				(string)reader["RegistrationNumber"],
				(string)reader["AccountName"],
				(string)reader["AccountType"],
				(decimal)reader["Balance"],
				(decimal)reader["InterestRate"],
				(DateTime)reader["CreatedDate"],
				(string)reader["AccountStatus"]);
		}
	}
}

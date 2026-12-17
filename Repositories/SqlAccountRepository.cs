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
		private readonly bool _isTrainee; // Er den indloggede en praktikant? Så må vi kun læse grundoplysninger

		private const string SelectColumns =
		"AccountId, CustomerId, AccountNumber, RegistrationNumber, AccountName, " + "Balance, AccountStatus";

		public SqlAccountRepository(string connectionString, bool isTrainee)
		{
			_connectionString = connectionString;
			_isTrainee = isTrainee;
		}

		public void Add(Account account)
		{
			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "INSERT INTO Account (CustomerId, AccountNumber, RegistrationNumber, " +
			 "AccountName, Balance, AccountStatus) " + "VALUES (@customerId, @accountNumber, @registrationNumber, @accountName, " +
			 "@balance, @accountStatus)";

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

			if (_isTrainee)
			{
				sql = "SELECT AccountId, CustomerId, AccountName, AccountStatus FROM vw_AccountBasic WHERE CustomerId = @customerId"; // Praktikanten må kun læse viewet
			}

			using SqlCommand command = new SqlCommand(sql, connection);
			command.Parameters.AddWithValue("@customerId", customerId);

			using SqlDataReader reader = command.ExecuteReader();

			while (reader.Read())
			{
				if (_isTrainee)
				{
					accounts.Add(ReadAccountBasic(reader)); // Kortere læsning til praktikanten
				}
				else
				{
					accounts.Add(ReadAccount(reader));
				}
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

			// CustomerId og Balance ændres ikke her
			string sql = "UPDATE Account SET AccountNumber = @accountNumber, " +
						 "RegistrationNumber = @registrationNumber, AccountName = @accountName, " +
						 "AccountStatus = @accountStatus " +
						 "WHERE AccountId = @accountId";

			using SqlCommand command = new SqlCommand(sql, connection);
			AddParameters(command, account);
			command.Parameters.AddWithValue("@accountId", account.AccountId);

			command.ExecuteNonQuery();
		}

		private static void AddParameters(SqlCommand command, Account account)
		{
			command.Parameters.AddWithValue("@customerId", account.CustomerId);
			command.Parameters.AddWithValue("@accountNumber", account.AccountNumber);
			command.Parameters.AddWithValue("@registrationNumber", account.RegistrationNumber);
			command.Parameters.AddWithValue("@accountName", account.AccountName);
			command.Parameters.AddWithValue("@balance", account.Balance);
			command.Parameters.AddWithValue("@accountStatus", account.AccountStatus.ToString()); // Enum-værdien bliver til tekst, fx "Open"
		}

		private static Account ReadAccount(SqlDataReader reader)
		{
			return new Account(
			(int)reader["AccountId"],
			(int)reader["CustomerId"],
			(string)reader["AccountNumber"],
			(string)reader["RegistrationNumber"],
			(string)reader["AccountName"],
			(decimal)reader["Balance"],
			Enum.Parse<AccountStatus>((string)reader["AccountStatus"]));
		}
		private static Account ReadAccountBasic(SqlDataReader reader) // Til praktikanten: kun grundoplysningerne fra viewet. Resten er tomt
		{
			return new Account(
			(int)reader["AccountId"],
			(int)reader["CustomerId"],
			string.Empty, // Kontonummer
			string.Empty, // Registreringsnummer
			(string)reader["AccountName"],
			0m, // Saldo vises ikke for praktikanten
			Enum.Parse<AccountStatus>((string)reader["AccountStatus"])); // Teksten fra databasen bliver til en enum-værdi
		}
	}
}

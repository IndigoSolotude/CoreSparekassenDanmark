using System;
using System.Collections.Generic;
using System.Text;
using Core.Models;
using Microsoft.Data.SqlClient;

namespace Core.Repositories
{
	public class SqlCustomerRepository : ICustomerRepository
	{
		private readonly string _connectionString;

		private const string SelectColumns =
			"CustomerId, FirstName, LastName, Email, Status, SSN, PhoneNumber, " +
			"Address, ZipCode, City, RegistrationDate, CustomerType";

		public SqlCustomerRepository(string connectionString)
		{
			_connectionString = connectionString;
		}

		public void Add(Customer customer)
		{
			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "INSERT INTO Customer (FirstName, LastName, Email, Status, SSN, " +
						 "PhoneNumber, Address, ZipCode, City, RegistrationDate, CustomerType) " +
						 "VALUES (@firstName, @lastName, @email, @status, @ssn, " +
						 "@phoneNumber, @address, @zipCode, @city, @registrationDate, @customerType)";

			using SqlCommand command = new SqlCommand(sql, connection);
			AddParameters(command, customer);

			command.ExecuteNonQuery();
		}

		public Customer? GetById(int id)
		{
			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "SELECT " + SelectColumns + " FROM Customer WHERE CustomerId = @id";

			using SqlCommand command = new SqlCommand(sql, connection);
			command.Parameters.AddWithValue("@id", id);

			using SqlDataReader reader = command.ExecuteReader();

			if (reader.Read())
			{
				return ReadCustomer(reader);
			}

			return null;
		}

		public List<Customer> Search(string searchText)
		{
			List<Customer> customers = new List<Customer>();

			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "SELECT " + SelectColumns + " FROM Customer " +
						 "WHERE SSN LIKE @searchText " +
						 "OR PhoneNumber LIKE @searchText " +
						 "OR FirstName LIKE @searchText " +
						 "OR LastName LIKE @searchText " +
						 "OR (FirstName + ' ' + LastName) LIKE @searchText";

			using SqlCommand command = new SqlCommand(sql, connection);
			command.Parameters.AddWithValue("@searchText", "%" + searchText + "%");

			using SqlDataReader reader = command.ExecuteReader();

			while (reader.Read())
			{
				customers.Add(ReadCustomer(reader));
			}

			return customers;
		}

		public List<Customer> GetAll()
		{
			List<Customer> customers = new List<Customer>();

			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "SELECT " + SelectColumns + " FROM Customer";

			using SqlCommand command = new SqlCommand(sql, connection);
			using SqlDataReader reader = command.ExecuteReader();

			while (reader.Read())
			{
				customers.Add(ReadCustomer(reader));
			}

			return customers;
		}

		public void Update(Customer customer)
		{
			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "UPDATE Customer SET FirstName = @firstName, LastName = @lastName, " +
						 "Email = @email, Status = @status, SSN = @ssn, " +
						 "PhoneNumber = @phoneNumber, Address = @address, ZipCode = @zipCode, " +
						 "City = @city, RegistrationDate = @registrationDate, " +
						 "CustomerType = @customerType " +
						 "WHERE CustomerId = @customerId";

			using SqlCommand command = new SqlCommand(sql, connection);
			AddParameters(command, customer);
			command.Parameters.AddWithValue("@customerId", customer.CustomerId);

			command.ExecuteNonQuery();
		}

		public void Delete(int id)
		{
			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "DELETE FROM Customer WHERE CustomerId = @id";

			using SqlCommand command = new SqlCommand(sql, connection);
			command.Parameters.AddWithValue("@id", id);

			command.ExecuteNonQuery();
		}

		private static void AddParameters(SqlCommand command, Customer customer)
		{
			command.Parameters.AddWithValue("@firstName", customer.FirstName);
			command.Parameters.AddWithValue("@lastName", customer.LastName);
			command.Parameters.AddWithValue("@email", customer.Email);
			command.Parameters.AddWithValue("@status", customer.Status);
			command.Parameters.AddWithValue("@ssn", customer.SSN);
			command.Parameters.AddWithValue("@phoneNumber", customer.PhoneNumber);
			command.Parameters.AddWithValue("@address", customer.Address);
			command.Parameters.AddWithValue("@zipCode", customer.ZipCode);
			command.Parameters.AddWithValue("@city", customer.City);
			command.Parameters.AddWithValue("@registrationDate", customer.RegistrationDate);
			command.Parameters.AddWithValue("@customerType", customer.CustomerType);
		}

		private static Customer ReadCustomer(SqlDataReader reader)
		{
			return new Customer(
				(int)reader["CustomerId"],
				(string)reader["FirstName"],
				(string)reader["LastName"],
				reader["Email"] as string ?? string.Empty,
				(string)reader["Status"],
				(string)reader["SSN"],
				reader["PhoneNumber"] as string ?? string.Empty,
				reader["Address"] as string ?? string.Empty,
				reader["ZipCode"] as string ?? string.Empty,
				reader["City"] as string ?? string.Empty,
				(DateTime)reader["RegistrationDate"],
				(string)reader["CustomerType"]);
		}

		private const string AvailableAmountColumns =
	"AvailableAmountId, CustomerId, Salary, RentalIncome, ChildBenefit, " +
	"HousingExpense, LoanAndRepayment, InsuranceAndSubscriptions, AvailableAmountUpdatedDate";

		public AvailableAmount? GetAvailableAmount(int customerId)
		{
			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "SELECT " + AvailableAmountColumns +
						 " FROM AvailableAmount WHERE CustomerId = @customerId";

			using SqlCommand command = new SqlCommand(sql, connection);
			command.Parameters.AddWithValue("@customerId", customerId);

			using SqlDataReader reader = command.ExecuteReader();

			if (reader.Read())
			{
				return ReadAvailableAmount(reader);
			}

			return null;
		}

		public void UpdateAvailableAmount(AvailableAmount availableAmount)
		{
			availableAmount.AvailableAmountUpdatedDate = DateTime.Now;

			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string updateSql = "UPDATE AvailableAmount SET Salary = @salary, RentalIncome = @rentalIncome, " +
							   "ChildBenefit = @childBenefit, HousingExpense = @housingExpense, " +
							   "LoanAndRepayment = @loanAndRepayment, " +
							   "InsuranceAndSubscriptions = @insuranceAndSubscriptions, " +
							   "AvailableAmountUpdatedDate = @updatedDate " +
							   "WHERE CustomerId = @customerId";

			using SqlCommand updateCommand = new SqlCommand(updateSql, connection);
			AddAvailableAmountParameters(updateCommand, availableAmount);

			int rowsAffected = updateCommand.ExecuteNonQuery();

			if (rowsAffected == 0)
			{
				string insertSql = "INSERT INTO AvailableAmount (CustomerId, Salary, RentalIncome, ChildBenefit, " +
								   "HousingExpense, LoanAndRepayment, InsuranceAndSubscriptions, " +
								   "AvailableAmountUpdatedDate) " +
								   "VALUES (@customerId, @salary, @rentalIncome, @childBenefit, " +
								   "@housingExpense, @loanAndRepayment, @insuranceAndSubscriptions, @updatedDate)";

				using SqlCommand insertCommand = new SqlCommand(insertSql, connection);
				AddAvailableAmountParameters(insertCommand, availableAmount);

				insertCommand.ExecuteNonQuery();
			}
		}

		private static void AddAvailableAmountParameters(SqlCommand command, AvailableAmount availableAmount)
		{
			command.Parameters.AddWithValue("@customerId", availableAmount.CustomerId);
			command.Parameters.AddWithValue("@salary", availableAmount.Salary);
			command.Parameters.AddWithValue("@rentalIncome", availableAmount.RentalIncome);
			command.Parameters.AddWithValue("@childBenefit", availableAmount.ChildBenefit);
			command.Parameters.AddWithValue("@housingExpense", availableAmount.HousingExpense);
			command.Parameters.AddWithValue("@loanAndRepayment", availableAmount.LoanAndRepayment);
			command.Parameters.AddWithValue("@insuranceAndSubscriptions", availableAmount.InsuranceAndSubscriptions);
			command.Parameters.AddWithValue("@updatedDate", availableAmount.AvailableAmountUpdatedDate);
		}

		private static AvailableAmount ReadAvailableAmount(SqlDataReader reader)
		{
			return new AvailableAmount(
				(int)reader["AvailableAmountId"],
				(int)reader["CustomerId"],
				(decimal)reader["Salary"],
				(decimal)reader["RentalIncome"],
				(decimal)reader["ChildBenefit"],
				(decimal)reader["HousingExpense"],
				(decimal)reader["LoanAndRepayment"],
				(decimal)reader["InsuranceAndSubscriptions"],
				(DateTime)reader["AvailableAmountUpdatedDate"]);
		}
	}
}

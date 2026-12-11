using System;
using System.Collections.Generic;
using System.Text;
using Core.Models;
using Microsoft.Data.SqlClient;

namespace Core.Repositories
{
	public class SqlCustomerRepository : ICustomerRepository
	{
		private readonly string _connectionString; // Forbindelsesstrengen til databasen

		private const string SelectColumns = // Kolonnerne, der hentes fra Customer. Samlet ét sted, så alle SELECT bruger samme rækkefølge
			"CustomerId, FirstName, LastName, Email, Status, SSN, PhoneNumber, " +
			"Address, ZipCode, City, RegistrationDate, CustomerType";

		public SqlCustomerRepository(string connectionString) // Får forbindelsesstrengen udefra
		{
			_connectionString = connectionString;
		}

		public void Add(Customer customer) // Indsætter en ny kunde. CustomerId laves af databasen
		{
			using SqlConnection connection = new SqlConnection(_connectionString); // Forbindelse til databasen. "using" lukker den automatisk, når metoden er færdig
			connection.Open(); // Åbner forbindelsen

			string sql = "INSERT INTO Customer (FirstName, LastName, Email, Status, SSN, " + // SQL-sætningen. Navnene med @ er parametre, der udfyldes nedenunder
						 "PhoneNumber, Address, ZipCode, City, RegistrationDate, CustomerType) " +
						 "VALUES (@firstName, @lastName, @email, @status, @ssn, " +
						 "@phoneNumber, @address, @zipCode, @city, @registrationDate, @customerType)";

			using SqlCommand command = new SqlCommand(sql, connection); // Pakker SQL-sætningen og forbindelsen sammen
			AddParameters(command, customer); // Udfylder @-parametrene med kundens værdier

			command.ExecuteNonQuery(); // Kører sætningen. Bruges, når vi ikke får data tilbage
		}

		public Customer? GetById(int id) // Henter én kunde. null, hvis ingen findes
		{
			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "SELECT " + SelectColumns + " FROM Customer WHERE CustomerId = @id";

			using SqlCommand command = new SqlCommand(sql, connection);
			command.Parameters.AddWithValue("@id", id); // Sætter id'et ind i @id. Parametre beskytter mod SQL injection

			using SqlDataReader reader = command.ExecuteReader(); // Kører sætningen og giver en læser, der går igennem resultatet række for række

			if (reader.Read()) // Read() går til næste række og giver false, når der ikke er flere
			{
				return ReadCustomer(reader); // Laver rækken om til et Customer-objekt
			}

			return null; // Ingen række fundet
		}

		public List<Customer> Search(string searchText) // Søger i CPR, telefon og navn
		{
			List<Customer> customers = new List<Customer>();

			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "SELECT " + SelectColumns + " FROM Customer " + // LIKE finder rækker, hvor feltet indeholder søgeteksten
						 "WHERE SSN LIKE @searchText " +
						 "OR PhoneNumber LIKE @searchText " +
						 "OR FirstName LIKE @searchText " +
						 "OR LastName LIKE @searchText " +
						 "OR (FirstName + ' ' + LastName) LIKE @searchText"; // Gør det muligt at søge på fuldt navn, fx "Anna Jensen"

			using SqlCommand command = new SqlCommand(sql, connection);
			command.Parameters.AddWithValue("@searchText", "%" + searchText + "%"); // % betyder "hvad som helst", så teksten må stå hvor som helst i feltet

			using SqlDataReader reader = command.ExecuteReader();

			while (reader.Read()) // Én runde pr. fundet række
			{
				customers.Add(ReadCustomer(reader)); // Lægger kunden i listen
			}

			return customers;
		}

		public List<Customer> GetAll() // Henter alle kunder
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

		public void Update(Customer customer) // Opdaterer en eksisterende kunde. Alle felter overskrives
		{
			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "UPDATE Customer SET FirstName = @firstName, LastName = @lastName, " +
						 "Email = @email, Status = @status, SSN = @ssn, " +
						 "PhoneNumber = @phoneNumber, Address = @address, ZipCode = @zipCode, " +
						 "City = @city, RegistrationDate = @registrationDate, " +
						 "CustomerType = @customerType " +
						 "WHERE CustomerId = @customerId"; // Uden WHERE ville ALLE kunder blive ændret

			using SqlCommand command = new SqlCommand(sql, connection);
			AddParameters(command, customer);
			command.Parameters.AddWithValue("@customerId", customer.CustomerId); // Id'et til WHERE

			command.ExecuteNonQuery();
		}

		public void Delete(int id) // Sletter kunden med det id
		{
			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "DELETE FROM Customer WHERE CustomerId = @id"; // Sletter kun den kunde, der har det id

			using SqlCommand command = new SqlCommand(sql, connection);
			command.Parameters.AddWithValue("@id", id);

			command.ExecuteNonQuery();
		}

		private static void AddParameters(SqlCommand command, Customer customer) // Hjælper: sætter kundens værdier ind i parametrene, så Add og Update ikke gentager det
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

		private static Customer ReadCustomer(SqlDataReader reader) // Hjælper: laver den aktuelle række om til et Customer-objekt
		{
			return new Customer(
				(int)reader["CustomerId"], // (int) omsætter værdien fra databasen til en int
				(string)reader["FirstName"],
				(string)reader["LastName"],
				reader["Email"] as string ?? string.Empty, // Kolonnen kan være NULL i databasen, så vi bruger tom tekst i stedet
				(string)reader["Status"],
				(string)reader["SSN"],
				reader["PhoneNumber"] as string ?? string.Empty,
				reader["Address"] as string ?? string.Empty,
				reader["ZipCode"] as string ?? string.Empty,
				reader["City"] as string ?? string.Empty,
				(DateTime)reader["RegistrationDate"],
				(string)reader["CustomerType"]);
		}

		private const string AvailableAmountColumns = // Kolonnerne, der hentes fra AvailableAmount
	"AvailableAmountId, CustomerId, Salary, RentalIncome, ChildBenefit, " +
	"HousingExpense, LoanAndRepayment, InsuranceAndSubscriptions, AvailableAmountUpdatedDate";

		public AvailableAmount? GetAvailableAmount(int customerId) // Henter kundens rådighedsbeløb. null, hvis kunden ikke har et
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

		public void UpdateAvailableAmount(AvailableAmount availableAmount) // Opdaterer rådighedsbeløbet. Findes det ikke endnu, oprettes det
		{
			availableAmount.AvailableAmountUpdatedDate = DateTime.Now; // Sætter opdateringstidspunktet til nu

			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string updateSql = "UPDATE AvailableAmount SET Salary = @salary, RentalIncome = @rentalIncome, " + // Prøver først at opdatere en eksisterende række
							   "ChildBenefit = @childBenefit, HousingExpense = @housingExpense, " +
							   "LoanAndRepayment = @loanAndRepayment, " +
							   "InsuranceAndSubscriptions = @insuranceAndSubscriptions, " +
							   "AvailableAmountUpdatedDate = @updatedDate " +
							   "WHERE CustomerId = @customerId";

			using SqlCommand updateCommand = new SqlCommand(updateSql, connection);
			AddAvailableAmountParameters(updateCommand, availableAmount);

			int rowsAffected = updateCommand.ExecuteNonQuery(); // Giver antallet af rækker, der blev ændret

			if (rowsAffected == 0) // 0 rækker = kunden har ikke noget rådighedsbeløb endnu
			{
				string insertSql = "INSERT INTO AvailableAmount (CustomerId, Salary, RentalIncome, ChildBenefit, " + // ...så opretter vi det i stedet
								   "HousingExpense, LoanAndRepayment, InsuranceAndSubscriptions, " +
								   "AvailableAmountUpdatedDate) " +
								   "VALUES (@customerId, @salary, @rentalIncome, @childBenefit, " +
								   "@housingExpense, @loanAndRepayment, @insuranceAndSubscriptions, @updatedDate)";

				using SqlCommand insertCommand = new SqlCommand(insertSql, connection);
				AddAvailableAmountParameters(insertCommand, availableAmount);

				insertCommand.ExecuteNonQuery();
			}
		}

		private static void AddAvailableAmountParameters(SqlCommand command, AvailableAmount availableAmount) // Hjælper: udfylder parametrene til rådighedsbeløbet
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

		private static AvailableAmount ReadAvailableAmount(SqlDataReader reader) // Hjælper: laver den aktuelle række om til et AvailableAmount-objekt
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

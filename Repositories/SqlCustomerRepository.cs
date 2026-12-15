using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Core.Models;
using Microsoft.Data.SqlClient;

namespace Core.Repositories
{
	public class SqlCustomerRepository : ICustomerRepository
	{
		private readonly string _connectionString; // Forbindelsesstrengen til databasen
		private readonly bool _isTrainee; // Er den indloggede en praktikant? Så må vi kun læse grundoplysninger

		private const string SelectColumns = // Kolonnerne, der hentes fra Customer. Samlet ét sted, så alle SELECT bruger samme rækkefølge
			"CustomerId, EmployeeId, CustomerFirstName, CustomerLastName, CustomerEmail, CustomerStatus, SSN, " +
			"CustomerPhoneNumber, CustomerAddress, CustomerZipCode, CustomerCity, RegistrationDate, CustomerType";

		public SqlCustomerRepository(string connectionString, bool isTrainee) // Får forbindelsesstrengen og om brugeren er praktikant udefra
		{
			_connectionString = connectionString;
			_isTrainee = isTrainee;
		}

		public void Add(Customer customer) // Indsætter en ny kunde. CustomerId laves af databasen
		{
			using SqlConnection connection = new SqlConnection(_connectionString); // Forbindelse til databasen. "using" lukker den automatisk, når metoden er færdig
			connection.Open(); // Åbner forbindelsen

			string sql = "INSERT INTO Customer (EmployeeId, CustomerFirstName, CustomerLastName, CustomerEmail, CustomerStatus, SSN, " + // SQL-sætningen. Navnene med @ er parametre, der udfyldes nedenunder
			 "CustomerPhoneNumber, CustomerAddress, CustomerZipCode, CustomerCity, RegistrationDate, CustomerType) " +
			 "VALUES (@employeeId, @firstName, @lastName, @email, @status, @ssn, " +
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

			if (_isTrainee)
			{
				sql = "SELECT CustomerId, CustomerFirstName, CustomerLastName, CustomerStatus, CustomerType, RegistrationDate " +
					  "FROM vw_CustomerBasic WHERE CustomerId = @id"; // Praktikanten må kun læse viewet
			}

			using SqlCommand command = new SqlCommand(sql, connection);
			command.Parameters.AddWithValue("@id", id); // Sætter id'et ind i @id. Parametre beskytter mod SQL injection

			using SqlDataReader reader = command.ExecuteReader(); // Kører sætningen og giver en læser, der går igennem resultatet række for række

			if (reader.Read()) // Read() går til næste række og giver false, når der ikke er flere
			{
				if (_isTrainee)
				{
					return ReadCustomerBasic(reader); // Kortere læsning til praktikanten
				}

				return ReadCustomer(reader); // Laver rækken om til et Customer-objekt
			}

			return null; // Ingen række fundet
		}

		public List<Customer> Search(string searchText) // Søger i CPR, telefon og navn
		{
			List<Customer> customers = new List<Customer>();

			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string procedureName = "usp_SearchCustomers"; // Rådgiver og administration søger i CPR, telefon og navn

			if (_isTrainee)
			{
				procedureName = "usp_SearchCustomersBasic"; // Praktikanten søger kun i navn og ser kun grundoplysninger
			}

			using SqlCommand command = new SqlCommand(procedureName, connection);
			command.CommandType = CommandType.StoredProcedure; // Fortæller at det er en stored procedure og ikke SQL-tekst

			command.Parameters.AddWithValue("@SearchText", searchText);

			using SqlDataReader reader = command.ExecuteReader();

			while (reader.Read()) // Én runde pr. fundet række
			{
				if (_isTrainee)
				{
					customers.Add(ReadCustomerBasic(reader)); // Kortere læsning til praktikanten
				}
				else
				{
					customers.Add(ReadCustomer(reader)); // Lægger kunden i listen
				}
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

			string sql = "UPDATE Customer SET CustomerFirstName = @firstName, CustomerLastName = @lastName, " +
			 "CustomerEmail = @email, CustomerStatus = @status, SSN = @ssn, " +
			 "CustomerPhoneNumber = @phoneNumber, CustomerAddress = @address, CustomerZipCode = @zipCode, " +
			 "CustomerCity = @city, RegistrationDate = @registrationDate, " +
			 "CustomerType = @customerType " +
			 "WHERE CustomerId = @customerId"; // Ret sikker på, at den er nødvendig? 

			using SqlCommand command = new SqlCommand(sql, connection);
			AddParameters(command, customer);
			command.Parameters.AddWithValue("@customerId", customer.CustomerId); // Id til WHERE

			command.ExecuteNonQuery();
		}

		private static void AddParameters(SqlCommand command, Customer customer) // Hjælper: sætter kundens værdier ind i parametrene, så Add og Update ikke gentager det
		{
			command.Parameters.AddWithValue("@employeeId", customer.EmployeeId);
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
			command.Parameters.AddWithValue("@customerType", customer.CustomerType == "Business"); 
		}

		private static Customer ReadCustomer(SqlDataReader reader) // Laver den aktuelle række om til et Customer-objekt
		{
			bool isBusiness = (bool)reader["CustomerType"]; // I databasen er det en bit: 1 = Business 0 = Private -- Tjek lige med Rakul
			string customerType = "Private";

			if (isBusiness)
			{
				customerType = "Business";
			}

			return new Customer(
				(int)reader["CustomerId"], // "int" omsætter værdien fra databasen til en int
				(int)reader["EmployeeId"],
				(string)reader["CustomerFirstName"],
				(string)reader["CustomerLastName"],
				reader["CustomerEmail"] as string ?? string.Empty, // Kolonnen kan være NULL i databasen så vi bruger tom tekst i stedet
				(string)reader["CustomerStatus"],
				(string)reader["SSN"],
				reader["CustomerPhoneNumber"] as string ?? string.Empty,
				reader["CustomerAddress"] as string ?? string.Empty,
				reader["CustomerZipCode"] as string ?? string.Empty,
				reader["CustomerCity"] as string ?? string.Empty,
				(DateTime)reader["RegistrationDate"],
				customerType);
		}

		private static Customer ReadCustomerBasic(SqlDataReader reader) // Til praktikanten: kun grundoplysningerne fra viewet. Resten er tomt
		{
			string customerType = "Private";

			if ((bool)reader["CustomerType"]) // 1 = Business 0 = Private
			{
				customerType = "Business";
			}

			return new Customer(
				(int)reader["CustomerId"],
				0, // Rådgiver vises ikke for praktikanten
				(string)reader["CustomerFirstName"],
				(string)reader["CustomerLastName"],
				string.Empty, // E-mail
				(string)reader["CustomerStatus"],
				string.Empty, // CPR
				string.Empty, // Telefon
				string.Empty, // Adresse
				string.Empty, // Postnummer
				string.Empty, // By
				(DateTime)reader["RegistrationDate"],
				customerType);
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

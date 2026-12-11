using System;
using System.Collections.Generic;
using System.Text;
namespace Core.Models
{
	public class Account // En kundes bankkonto
	{
		public int AccountId { get; }
		public int CustomerId { get; } // Kunden, der ejer kontoen
		public string AccountNumber { get; set; }
		public string RegistrationNumber { get; set; }
		public string AccountName { get; set; }
		public string AccountType { get; set; }
		public decimal Balance { get; } // Kun "get": saldoen opdateres af databasen, ikke af koden
		public decimal InterestRate { get; set; }
		public DateTime CreatedDate { get; set; }
		public string AccountStatus { get; set; }

		public Account(int accountId, int customerId, string accountNumber,
			string registrationNumber, string accountName, string accountType,
			decimal balance, decimal interestRate, DateTime createdDate,
			string accountStatus)
		{
			AccountId = accountId;
			CustomerId = customerId;
			AccountNumber = accountNumber;
			RegistrationNumber = registrationNumber;
			AccountName = accountName;
			AccountType = accountType;
			Balance = balance;
			InterestRate = interestRate;
			CreatedDate = createdDate;
			AccountStatus = accountStatus;
		}
	}
}
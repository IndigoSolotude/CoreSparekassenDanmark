using System;
using System.Collections.Generic;
using System.Text;
namespace Core.Models
{
	public class Account // En kundes bankkonto (altså objektet)
	{
		public int AccountId { get; }
		public int CustomerId { get; } // Kunden der ejer kontoen
		public string AccountNumber { get; set; }
		public string RegistrationNumber { get; set; }
		public string AccountName { get; set; }
		public decimal Balance { get; } // Kun "get": saldoen opdateres af databasen, ikke af koden
		public AccountStatus AccountStatus { get; set; }

		public Account(int accountId, int customerId, string accountNumber, string registrationNumber, string accountName, decimal balance, AccountStatus accountStatus)
		{
			AccountId = accountId;
			CustomerId = customerId;
			AccountNumber = accountNumber;
			RegistrationNumber = registrationNumber;
			AccountName = accountName;
			Balance = balance;
			AccountStatus = accountStatus;
		}
	}
}
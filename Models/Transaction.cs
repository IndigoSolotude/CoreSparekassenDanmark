using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models
{
	public class Transaction // En overførsel mellem to konti
	{
		public int TransactionId { get; }
		public int EmployeeId { get; } // Medarbejderen, der har oprettet overførslen
		public int TransactionDebitAccountId { get; }
		public int TransactionCreditAccountId { get; }
		public TransactionType TransactionType { get; set; } // InstantTransfer eller StandardTransfer
		public DateTime TransactionDate { get; set; }
		public decimal TransactionAmount { get; set; }
		public string TransactionReference { get; set; }

		public Transaction(int transactionId, int employeeId, int TransactiondebitAccountId, int TransactioncreditAccountId, TransactionType transactionType, DateTime transactionDate, decimal transactionAmount, string Transactionreference)
		{
			TransactionId = transactionId;
			EmployeeId = employeeId;
			TransactionDebitAccountId = TransactiondebitAccountId;
			TransactionCreditAccountId = TransactioncreditAccountId;
			TransactionType = transactionType;
			TransactionDate = transactionDate;
			TransactionAmount = transactionAmount;
			TransactionReference = Transactionreference;
		}


		public bool ValidateTransaction(Account debitAccount) // Tjekker, om overførslen kan gennemføres
		{
			if (TransactionAmount <= 0) // Hvis beløbet er under 0
			{
				return false;
			}

			if (TransactionDebitAccountId == TransactionCreditAccountId) // Hvis Debitkonto er det samme som Kreditkonto
			{
				return false;
			}

			if (debitAccount.AccountId != TransactionDebitAccountId) // Hvis debitkontonummer-feltet ikke matcher DebitkontoID'et
			{
				return false;
			}

			if (debitAccount.Balance < TransactionAmount) // Hvis saldoen er mindre end det beløb, man gerne vil overføre
			{
				return false;
			}

			return true; // Basically, hvis der er nok penge på kontoen >> Overførslen sker
		}

	}
}

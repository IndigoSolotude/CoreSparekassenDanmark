using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models
{
	public class Transaction // En overførsel mellem to konti
	{
		public int TransactionId { get; }
		public int? FixedTransferId { get; set; } // ? fordi kun overførsler fra en fast overførsel har et id
		public int DebitAccountId { get; }
		public int CreditAccountId { get; }
		public bool IsFixedTransfer { get; set; }
		public TransactionType TransactionType { get; set; } // InstantTransfer eller StandardTransfer
		public TransactionStatus TransactionStatus { get; set; } // Pending, Processing eller Completed
		public DateTime TransactionDate { get; set; }
		public decimal TransactionAmount { get; set; }
		public string Reference { get; set; }

		public Transaction(int transactionId, int? fixedTransferId, int debitAccountId,
			int creditAccountId, bool isFixedTransfer, TransactionType transactionType,
			TransactionStatus transactionStatus, DateTime transactionDate,
			decimal transactionAmount, string reference)
		{
			TransactionId = transactionId;
			FixedTransferId = fixedTransferId;
			DebitAccountId = debitAccountId;
			CreditAccountId = creditAccountId;
			IsFixedTransfer = isFixedTransfer;
			TransactionType = transactionType;
			TransactionStatus = transactionStatus;
			TransactionDate = transactionDate;
			TransactionAmount = transactionAmount;
			Reference = reference;
		}


		public bool ValidateTransaction(Account debitAccount) // Tjekker, om overførslen kan gennemføres
		{
			if (TransactionAmount <= 0) // Hvis beløbet er under 0
			{
				return false;
			}

			if (DebitAccountId == CreditAccountId) // Hvis Debitkonto er det samme som Kreditkonto
			{
				return false;
			}

			if (debitAccount.AccountId != DebitAccountId) // Hvis debitkontonummer-feltet ikke matcher DebitkontoID'et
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

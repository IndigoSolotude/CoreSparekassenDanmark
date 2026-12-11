using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models
{
	public class Transaction
	{
		public int TransactionId { get; }
		public int? FixedTransferId { get; set; }
		public int DebitAccountId { get; }
		public int CreditAccountId { get; }
		public bool IsFixedTransfer { get; set; }
		public TransactionType TransactionType { get; set; }
		public TransactionStatus TransactionStatus { get; set; }
		public DateTime TransactionDate { get; set; }
		public decimal Amount { get; set; }
		public string Reference { get; set; }

		public Transaction(int transactionId, int? fixedTransferId, int debitAccountId,
			int creditAccountId, bool isFixedTransfer, TransactionType transactionType,
			TransactionStatus transactionStatus, DateTime transactionDate,
			decimal amount, string reference)
		{
			TransactionId = transactionId;
			FixedTransferId = fixedTransferId;
			DebitAccountId = debitAccountId;
			CreditAccountId = creditAccountId;
			IsFixedTransfer = isFixedTransfer;
			TransactionType = transactionType;
			TransactionStatus = transactionStatus;
			TransactionDate = transactionDate;
			Amount = amount;
			Reference = reference;
		}


		public bool ValidateTransaction(Account debitAccount)
		{
			if (Amount <= 0) // Hvis saldoen er under 0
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

			if (debitAccount.Balance < Amount) // Hvis saldoen er mindre end det beløb, man gerne vil overføre
			{
				return false;
			}

			return true; // Basically, hvis der er nok penge på kontoen >> Overførslen sker
		}

		public bool ValidateFixedTransfer()
		{
			return IsFixedTransfer && FixedTransferId.HasValue;
		}

	}
}

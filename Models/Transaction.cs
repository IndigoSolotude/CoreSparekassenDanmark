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
	}
}

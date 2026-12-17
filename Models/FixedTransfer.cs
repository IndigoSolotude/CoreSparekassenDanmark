using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models
{
	public class FixedTransfer // En fast overførsel, der gentages med et interval
	{
		public int FixedTransferId { get; }
		public int EmployeeId { get; } // Medarbejderen, der har oprettet overførslen
		public int TransactionDebitAccountId { get; }
		public int TransactionCreditAccountId { get; }
		public decimal Amount { get; set; }
		public TransactionInterval Interval { get; set; } // Daily, Monthly eller Annually
		public DateTime StartDate { get; set; }
		public DateTime EndDate { get; set; }
		public string Description { get; set; }
		public string Status { get; set; }
		public string RecipientName { get; set; } // Modtagerens navn

		public FixedTransfer(int fixedTransferId, int employeeId, int transactiondebitAccountId, int transactioncreditAccountId,
			decimal amount, TransactionInterval interval, DateTime startDate,
			DateTime endDate, string description, string status, string recipientName)
		{
			FixedTransferId = fixedTransferId;
			EmployeeId = employeeId;
            TransactionDebitAccountId = transactiondebitAccountId;
            TransactionCreditAccountId = transactioncreditAccountId;
			Amount = amount;
			Interval = interval;
			StartDate = startDate;
			EndDate = endDate;
			Description = description;
			Status = status;
			RecipientName = recipientName;
		}

		public bool ValidateFixedTransfer() // Tjekker, at beløbet er positivt, at kontiene er forskellige, og at slutdatoen er efter startdatoen
		{
			if (Amount <= 0)
			{
				return false;
			}

			if (TransactionDebitAccountId == TransactionCreditAccountId)
			{
				return false;
			}

			if (EndDate <= StartDate)
			{
				return false;
			}

			return true;
		}
	}
}

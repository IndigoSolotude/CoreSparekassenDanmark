using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models
{
	public class FixedTransfer
	{
		public int FixedTransferId { get; }
		public int DebitAccountId { get; }
		public int CreditAccountId { get; }
		public decimal Amount { get; set; }
		public TransactionInterval Interval { get; set; }
		public DateTime StartDate { get; set; }
		public DateTime EndDate { get; set; }
		public string Description { get; set; }
		public string Status { get; set; }
		public string RecipientName { get; set; }

		public FixedTransfer(int fixedTransferId, int debitAccountId, int creditAccountId,
			decimal amount, TransactionInterval interval, DateTime startDate,
			DateTime endDate, string description, string status, string recipientName)
		{
			FixedTransferId = fixedTransferId;
			DebitAccountId = debitAccountId;
			CreditAccountId = creditAccountId;
			Amount = amount;
			Interval = interval;
			StartDate = startDate;
			EndDate = endDate;
			Description = description;
			Status = status;
			RecipientName = recipientName;
		}

		public bool ValidateFixedTransfer()
		{
			if (Amount <= 0)
			{
				return false;
			}

			if (DebitAccountId == CreditAccountId)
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

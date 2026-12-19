using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models
{
	public class FixedTransfer // En fast overførsel, der gentages med et interval
	{
		public int FixedTransferId { get; }
		public int EmployeeId { get; } // Medarbejderen, der har oprettet overførslen
		public int FixedTransferDebitAccountId { get; }
		public int FixedTransferCreditAccountId { get; }
		public decimal FixedTransferAmount { get; set; }
		public FixedTransferInterval FixedTransferInterval { get; set; } // Daily, Monthly eller Annually
		public DateTime FixedTransferStartDate { get; set; }
		public DateTime FixedTransferEndDate { get; set; }
		public string FixedTransferDescription { get; set; }
		public FixedTransferStatus FixedTransferStatus { get; set; }
		public string FixedTransferRecipientName { get; set; } // Modtagerens navn

		public FixedTransfer(int fixedTransferId, int employeeId, int fixedtransferdebitAccountId, int fixedtransfercreditAccountId,
			decimal fixedtransferamount, FixedTransferInterval fixedtransferinterval, DateTime fixedtransferstartDate,
			DateTime fixedtransferendDate, string fixedtransferdescription, FixedTransferStatus fixedtransferstatus, string fixedtransferrecipientName)
		{
			FixedTransferId = fixedTransferId;
			EmployeeId = employeeId;
            FixedTransferDebitAccountId = fixedtransferdebitAccountId;
            FixedTransferCreditAccountId = fixedtransfercreditAccountId;
            FixedTransferAmount = fixedtransferamount;
			FixedTransferInterval = fixedtransferinterval;
            FixedTransferStartDate = fixedtransferstartDate;
            FixedTransferEndDate = fixedtransferendDate;
            FixedTransferDescription = fixedtransferdescription;
            FixedTransferStatus = fixedtransferstatus;
            FixedTransferRecipientName = fixedtransferrecipientName;
		}

		public bool ValidateFixedTransfer() // Tjekker, at beløbet er positivt, at kontiene er forskellige, og at slutdatoen er efter startdatoen
		{
			if (FixedTransferAmount <= 0)
			{
				return false;
			}

			if (FixedTransferDebitAccountId == FixedTransferCreditAccountId)
			{
				return false;
			}

			if (FixedTransferEndDate <= FixedTransferStartDate)
			{
				return false;
			}

			return true;
		}
	}
}

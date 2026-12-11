using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models
{
	public enum TransactionStatus // Hvor langt en overførsel er nået
	{
		Pending,
		Processing,
		Completed
	}
}

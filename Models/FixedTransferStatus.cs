using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models
{
	public enum FixedTransferStatus // Om en fast overførsel er aktiv, sat på pause eller annulleret
	{
		Active,
		Paused,
		Cancelled
	}
}
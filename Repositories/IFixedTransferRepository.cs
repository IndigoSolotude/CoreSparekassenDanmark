using System;
using System.Collections.Generic;
using System.Text;
using Core.Models;

namespace Core.Repositories
{
	public interface IFixedTransferRepository : IRepository<FixedTransfer>
	{
		List<FixedTransfer> GetByAccountId(int accountId); // Henter de faste overførsler, hvor kontoen er afsender
	}
}

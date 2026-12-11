using System;
using System.Collections.Generic;
using System.Text;
using Core.Models;

namespace Core.Repositories
{
	public interface ITransactionRepository : IRepository<Transaction>
	{
		List<Transaction> GetByAccountId(int accountId); // Henter overførsler både ind og ud af kontoen
	}
}

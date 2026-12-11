using System;
using System.Collections.Generic;
using System.Text;
using Core.Models;

namespace Core.Repositories
{
	public interface IAccountRepository : IRepository<Account>
	{
		List<Account> GetByCustomerId(int customerId);
		Account? GetByAccountNumber(string accountNumber);
	}
}

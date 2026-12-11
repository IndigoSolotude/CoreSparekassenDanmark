using System;
using System.Collections.Generic;
using System.Text;
using Core.Models;

namespace Core.Repositories
{
	public interface IAccountRepository : IRepository<Account> // Arver de fælles metoder og tilføjer to egne
	{
		List<Account> GetByCustomerId(int customerId); // Henter alle en kundes konti
		Account? GetByAccountNumber(string accountNumber); // Finder en konto ud fra kontonummer. ? hvis ingen findes
	}
}

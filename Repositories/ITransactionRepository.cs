using System;
using System.Collections.Generic;
using System.Text;
using Core.Models;

namespace Core.Repositories
{
	public interface ITransactionRepository
	{
		void Add(Transaction transaction); // Opretter en ny overførsel
		Transaction? GetById(int id); // Henter EN overførsel
		List<Transaction> GetAll(); // Henter alle overførsler
		List<Transaction> GetByAccountId(int accountId); // Henter overførsler i kontoen
	}
}

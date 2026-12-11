using System;
using System.Collections.Generic;
using System.Text;
using Core.Models;

namespace Core.Repositories
{
	public interface ICaseRepository : IRepository<Case>
	{
		List<Case> GetByCustomerId(int customerId); // Henter alle en kundes sager
	}
}

using System;
using System.Collections.Generic;
using System.Text;
using Core.Models;

namespace Core.Repositories
{
	public interface ICustomerRepository : IRepository<Customer>
	{
		List<Customer> Search(string searchText);
		AvailableAmount? GetAvailableAmount(int customerId);
		void UpdateAvailableAmount(AvailableAmount availableAmount);
	}
}


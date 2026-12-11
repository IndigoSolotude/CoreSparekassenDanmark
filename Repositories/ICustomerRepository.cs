using System;
using System.Collections.Generic;
using System.Text;
using Core.Models;

namespace Core.Repositories
{
	public interface ICustomerRepository : IRepository<Customer>
	{
		List<Customer> Search(string searchText); // Søger efter kunder ud fra en søgetekst
		AvailableAmount? GetAvailableAmount(int customerId); // Henter kundens rådighedsbeløb. ? hvis kunden ikke har et
		void UpdateAvailableAmount(AvailableAmount availableAmount); // Gemmer ændringer i kundens rådighedsbeløb
	}
}


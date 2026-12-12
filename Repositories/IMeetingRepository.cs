using System;
using System.Collections.Generic;
using System.Text;
using Core.Models;

namespace Core.Repositories
{
	public interface IMeetingRepository : IRepository<Meeting>
	{
		List<Meeting> GetByMonth(int employeeId, int year, int month); // Henter medarbejderens møder i en bestemt måned
		void Delete(int id); // Sletter det valgte møde's ID (altså det møde man er inde på)
	}
}

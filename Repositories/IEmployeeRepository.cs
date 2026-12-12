using Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Repositories
{
	public interface IEmployeeRepository : IRepository<Employee>
	{
		Employee? GetByUsername(string username); // Finder en medarbejder ud fra brugernavn, bruges ved login
		void Delete(int id); // Sletter medarbejderen (via ID) - Dog, tænker jeg ikke nødvendigvis denne er så nødvendig som andre, da vi på nuværende tidspunkt ikke har behov for det (med det kommer eventuelt til næste eksamen)
	}
}

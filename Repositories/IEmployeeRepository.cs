using Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Repositories
{
	public interface IEmployeeRepository : IRepository<Employee>
	{
		Employee? GetByUsername(string username);
	}
}

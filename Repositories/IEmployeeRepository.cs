using Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Repositories
{
	public interface IEmployeeRepository // : SqlEmployeeRepository (når repo'ernes kode er lavet)
	{
		Employee? GetByUsername(string username); // Skulle bruge denne til Login-Logik -Noa
	}
}
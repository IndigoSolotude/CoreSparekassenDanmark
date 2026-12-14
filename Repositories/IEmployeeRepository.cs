using Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Repositories
{
	public interface IEmployeeRepository // Arver ikke fra IRepository, da vi kun har brug for den medarbejder, der er logget ind
	{
		Employee? GetCurrentEmployee(); // Henter den medarbejder, der er logget ind via proceduren usp_GetCurrentEmployee (database gøgl)
	}
}
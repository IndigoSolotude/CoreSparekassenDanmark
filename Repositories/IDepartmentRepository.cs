using System;
using System.Collections.Generic;
using System.Text;
using Core.Models;

namespace Core.Repositories
{
	public interface IDepartmentRepository // Arver ikke fra IRepository, da afdelinger kun skal læses
	{
		Department? GetById(int id); // Henter én afdeling. ? fordi den måske ikke findes
		List<Department> GetAll(); // Henter alle afdelinger
	}
}

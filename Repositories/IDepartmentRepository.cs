using System;
using System.Collections.Generic;
using System.Text;
using Core.Models;

namespace Core.Repositories
{
	public interface IDepartmentRepository
	{
		Department? GetById(int id);
		List<Department> GetAll();
	}
}

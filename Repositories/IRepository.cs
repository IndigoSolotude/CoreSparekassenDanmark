using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Repositories
{
	public interface IRepository<T> // Public Interface, de andre skal arve fra
	{
		void Add(T entity);
		T? GetById(int id);
		List<T> GetAll();
		void Update(T entity);
		void Delete(int id);
	}
}

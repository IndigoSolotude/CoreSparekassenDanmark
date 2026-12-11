using System;
using System.Collections.Generic;
using System.Text;
using Core.Models;

namespace Core.Repositories
{
	public interface INewsRepository : IRepository<News>
	{
		void Add(News news, int employeeId);
		List<NewsCategory> GetCategories();
	}
}

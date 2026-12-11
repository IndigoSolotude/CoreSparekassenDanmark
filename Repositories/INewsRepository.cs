using System;
using System.Collections.Generic;
using System.Text;
using Core.Models;

namespace Core.Repositories
{
	public interface INewsRepository : IRepository<News>
	{
		void Add(News news, int employeeId); // Gemmer nyheden og knytter udgiveren til den
		List<NewsCategory> GetCategories(); // Henter kategorierne til dropdownen
	}
}

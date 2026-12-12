using System;
using System.Collections.Generic;
using System.Text;
using Core.Models;

namespace Core.Repositories
{
	public interface INewsRepository : IRepository<News>
	{
		void Add(News news, int employeeId); // Gemmer nyheden og knytter udgiveren (altså vores Employee) til den
		List<NewsCategory> GetCategories(); // Henter kategorierne til dropdownen
		void Delete(int id); // Denne sletter nyheden med det ID som man har valgt (altså selve nyheden man er inde på)
	}
}

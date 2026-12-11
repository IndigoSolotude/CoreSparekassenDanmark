using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Repositories
{
	public interface IRepository<T> // Public Interface, de andre skal arve fra
	{
		void Add(T entity); // Gemmer en ny række i databasen
		T? GetById(int id); // Henter én række. ? fordi den måske ikke findes
		List<T> GetAll(); // Henter alle rækker
		void Update(T entity); // Opdaterer en eksisterende række
		void Delete(int id); // Sletter rækken med det id
	}
}

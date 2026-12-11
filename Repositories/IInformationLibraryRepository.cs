using System;
using System.Collections.Generic;
using System.Text;
using Core.Models;

namespace Core.Repositories
{
	public interface IInformationLibraryRepository // Arver ikke fra IRepository, da dokumenterne ændres ét ad gangen
	{
		InformationLibrary? GetById(int id); // Henter biblioteket med alle dokumenterne. ? hvis det ikke findes
		void AddDocument(Document document); // Tilføjer et dokument til biblioteket
		void UpdateDocument(Document document); // Opdaterer et dokument
		void DeleteDocument(int documentId); // Sletter dokumentet med det id
	}
}

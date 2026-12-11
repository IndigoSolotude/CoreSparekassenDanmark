using System;
using System.Collections.Generic;
using System.Text;
using Core.Models;

namespace Core.Repositories
{
	public interface IInformationLibraryRepository
	{
		InformationLibrary? GetById(int id);
		void AddDocument(Document document);
		void UpdateDocument(Document document);
		void DeleteDocument(int documentId);
	}
}

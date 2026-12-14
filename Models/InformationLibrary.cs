using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models
{
	public class InformationLibrary // Biblioteket med dokumenterne
	{
		public int InformationLibraryId { get; }
		private List<Document> _documents; // Privat, så listen kun kan læses via GetDocuments()

		public InformationLibrary(int informationLibraryId, List<Document> documents)
		{
			InformationLibraryId = informationLibraryId;
			_documents = documents;
		}

		public List<Document> GetDocuments() // Giver adgang til bibliotekets dokumenter
		{
			return _documents;
		}
	}
}
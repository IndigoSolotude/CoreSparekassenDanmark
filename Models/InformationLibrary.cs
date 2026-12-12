using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models
{
	public class InformationLibrary
	{
		public int InformationLibraryId { get; }
		private List<Document> _documents;

		public InformationLibrary(int informationLibraryId, List<Document> documents)
		{
			InformationLibraryId = informationLibraryId;
			_documents = documents;
		}

		public List<Document> GetDocuments()
		{
			return _documents;
		}
	}
}
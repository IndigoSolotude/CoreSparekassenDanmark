using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models
{
	public class Document
	{
		public int DocumentId { get; }
		public int InformationLibraryId { get; }
		public string Title { get; set; }
		public string DocumentCategory { get; set; }
		public string LegalArea { get; set; }
		public string LegalSource { get; set; }
		public string LegalReference { get; set; }
		public DateTime EffectiveDate { get; set; }
		public DocumentStatus DocumentStatus { get; set; }
		public string Summary { get; set; }
		public string FilePath { get; set; }
		public DateTime RegistrationDate { get; set; }

		public Document(int documentId, int informationLibraryId, string title,
			string documentCategory, string legalArea, string legalSource,
			string legalReference, DateTime effectiveDate,
			DocumentStatus documentStatus, string summary, string filePath,
			DateTime registrationDate)
		{
			DocumentId = documentId;
			InformationLibraryId = informationLibraryId;
			Title = title;
			DocumentCategory = documentCategory;
			LegalArea = legalArea;
			LegalSource = legalSource;
			LegalReference = legalReference;
			EffectiveDate = effectiveDate;
			DocumentStatus = documentStatus;
			Summary = summary;
			FilePath = filePath;
			RegistrationDate = registrationDate;
		}
	}
}

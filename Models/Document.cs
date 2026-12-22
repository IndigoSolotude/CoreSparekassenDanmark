using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models
{
	public class Document // Et juridisk dokument i informationsbiblioteket
	{
		public int DocumentId { get; }
		public int InformationLibraryId { get; }
		public string Title { get; set; }
		public string DocumentCategory { get; set; }
		public string LegalArea { get; set; }
		public string LegalSource { get; set; }
		public string LegalReference { get; set; }
		public DateTime EffectiveDate { get; set; } // Datoen, dokumentet træder i kraft
		public DocumentStatus DocumentStatus { get; set; } // Active (gældende) eller Repealed (ophævet)
		public string Summary { get; set; }
		public string FilePath { get; set; } // Placeringen af selve dokumentfilen
		public DateTime RegistrationDate { get; set; } // Datoen, dokumentet blev registreret i biblioteket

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

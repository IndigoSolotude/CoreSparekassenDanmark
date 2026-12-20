using System;
using System.Collections.Generic;
using System.Windows.Input;
using Core.Commands;
using Core.Models;
using Core.Repositories;
using System.IO;
using Microsoft.Win32;

namespace Core.ViewModels
{
	public class CreateDocumentViewModel : ViewModelBase
	{
		// Fields
		private readonly IInformationLibraryRepository _informationLibraryRepository; // Repository til biblioteket
		private readonly int _informationLibraryId; // Biblioteket, det nye dokument kommer ind i
		private readonly Employee _publisher; // Medarbejderen, der opretter dokumentet
		private string _filePath = string.Empty; // Hele stien til den valgte fil

		// Constructor
		public CreateDocumentViewModel(IInformationLibraryRepository informationLibraryRepository, int informationLibraryId, Employee publisher)
		{
			_informationLibraryRepository = informationLibraryRepository; // Gemmer repository
			_informationLibraryId = informationLibraryId; // Gemmer biblioteket
			_publisher = publisher; // Gemmer udgiveren
			UploadFileCommand = new RelayCommand(_ => ExecuteUploadFile()); // "Upload fil"-feltet -- Som de andre, er ikke sikker på denne. Kunne evt. være noget kosmetisk
			CreateDocumentCommand = new RelayCommand(_ => ExecuteCreateDocument(), // "Opret dokument"-knappen - Der skal være en titel og valg i vores dropdown
			_ => !string.IsNullOrWhiteSpace(Title) && SelectedDocumentType != string.Empty && SelectedLegalArea != string.Empty
			&& SelectedLegalSource != string.Empty && SelectedStatus != string.Empty);
			CancelCreateCommand = new RelayCommand(_ => ExecuteCancelCreate()); // "Annuller"-knappen
			CloseReceiptCommand = new RelayCommand(_ => ExecuteCloseReceipt()); // "Luk"-knappen på kvitteringen
		}

		// Properties
		private string _title = string.Empty;
		public string Title // Dokumentets titel
		{
			get => _title;
			set { _title = value; OnPropertyChanged(); }
		}

		public List<string> DocumentTypeList { get; } = new List<string> { "Lov", "Bekendtgørelse", "Vejledning", "Retningslinjer" }; // Eksempler
		private string _selectedDocumentType = string.Empty;
		public string SelectedDocumentType // Valgt dokumenttype
		{
			get => _selectedDocumentType;
			set { _selectedDocumentType = value; OnPropertyChanged(); }
		}

		public List<string> LegalAreaList { get; } = new List<string> { "Hvidvask og terrorfinansiering", "Kreditret", "Forbrugerbeskyttelse" }; // Eksempler
		private string _selectedLegalArea = string.Empty;
		public string SelectedLegalArea // Valgt retsområde
		{
			get => _selectedLegalArea;
			set { _selectedLegalArea = value; OnPropertyChanged(); }
		}

		public List<string> LegalSourceList { get; } = new List<string> { "Finanstilsynet", "Folketinget", "Datatilsynet" }; // Eksempler
		private string _selectedLegalSource = string.Empty;
		public string SelectedLegalSource // Valgt retskilde
		{
			get => _selectedLegalSource;
			set { _selectedLegalSource = value; OnPropertyChanged(); }
		}

		private string _legalReference = string.Empty;
		public string LegalReference // Lov- eller sagshenvisning
		{
			get => _legalReference;
			set { _legalReference = value; OnPropertyChanged(); }
		}

		private DateTime _effectiveDate = DateTime.Today;
		public DateTime EffectiveDate // Ikrafttrædelsesdato
		{
			get => _effectiveDate;
			set { _effectiveDate = value; OnPropertyChanged(); }
		}

		public List<string> StatusList { get; } = new List<string> { "Gældende", "Ophævet" };
		private string _selectedStatus = string.Empty;
		public string SelectedStatus // Valgt status
		{
			get => _selectedStatus;
			set { _selectedStatus = value; OnPropertyChanged(); }
		}

		private string _summary = string.Empty;
		public string Summary // Kort resumé
		{
			get => _summary;
			set { _summary = value; OnPropertyChanged(); }
		}

		private string _fileName = string.Empty;
		public string FileName // Navnet på den valgte fil, som vises i Viewet ---- Skal lige dobbelttjekke denne - Noa
		{
			get => _fileName;
			set { _fileName = value; OnPropertyChanged(); }
		}

		public DateTime CreatedDate { get; } = DateTime.Now; // Registreringsdatoen. Kun "Get" fordi datoen bliver sat, så snart man åbner CreateDocument

		private bool _isReceiptVisible;
		public bool IsReceiptVisible // Vises kvitteringen?
		{
			get => _isReceiptVisible;
			set { _isReceiptVisible = value; OnPropertyChanged(); }
		}

		private Document? _createdDocument; // ? fordi der ikke er oprettet noget før man trykker på knappen
		public Document? CreatedDocument // Det dokument, der lige er oprettet - Kvitteringen viser det
		{
			get => _createdDocument;
			set { _createdDocument = value; OnPropertyChanged(); }
		}

		private string _errorMessage = String.Empty;
		public string ErrorMessage
		{
			get => _errorMessage;
			set { _errorMessage = value; OnPropertyChanged(); }
		}

		// Commands
		public ICommand UploadFileCommand { get; }
		public ICommand CreateDocumentCommand { get; }
		public ICommand CancelCreateCommand { get; }
		public ICommand CloseReceiptCommand { get; }

		// Events
		public event EventHandler<Document>? DocumentCreated; // Melder at et dokument er oprettet og kvitteringen er lukket 
		public event EventHandler? CreateCancelled; // Melder at brugeren annullerede (Klokken)


		// Methods
		private void ExecuteUploadFile() // Lader brugeren vælge en fil --- Igen; jeg er nødt til at finde ud af, hvordan og hvorledes jeg gør det her. Jeg tænker umiddelbart at vi kunne lave et Trigger baseret Event, der bare "agerer" som et upload.
		{
			OpenFileDialog dialog = new OpenFileDialog(); // Windows' egen "vælg fil"-dialog

			if (dialog.ShowDialog() == true) // true betyder, at brugeren valgte en fil
			{
				_filePath = dialog.FileName; // Gemmer hele stien
				FileName = Path.GetFileName(dialog.FileName); // Viser kun filens navn
			}
		}

		private void ExecuteCreateDocument() // Gemmer dokumentet og viser kvitteringen
		{
			DocumentStatus status = DocumentStatus.Active; // Gældende som udgangspunkt

			if (SelectedStatus == "Ophævet")
			{
				status = DocumentStatus.Repealed;
			}

			Document document = new Document(0, _informationLibraryId, Title, SelectedDocumentType, SelectedLegalArea,SelectedLegalSource, LegalReference, EffectiveDate, status, Summary, _filePath, CreatedDate); // 0, fordi databasen laver id'et

			try
			{
				_informationLibraryRepository.AddDocument(document, _publisher.EmployeeId);
				CreatedDocument = document;
				IsReceiptVisible = true;
			}
			catch (Exception)
			{
				ErrorMessage = "Dokumentet kunne ikke oprettes. Tjek dine rettigheder";
			}
		}

		private void ExecuteCancelCreate() // Melder at brugeren vil afbryde
		{
			CreateCancelled?.Invoke(this, EventArgs.Empty);
		}

		private void ExecuteCloseReceipt() // Lukker kvitteringen og melder at dokumentet er oprettet
		{
			IsReceiptVisible = false;

			if (CreatedDocument != null)
			{
				DocumentCreated?.Invoke(this, CreatedDocument); // Sender det nye dokument 
			}
		}
	}
}
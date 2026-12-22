using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows.Input;
using Core.Commands;
using Core.Models;
using Core.Repositories;

namespace Core.ViewModels
{
	public class InformationLibraryViewModel : ViewModelBase
	{
		// Fields
		private readonly IInformationLibraryRepository _informationLibraryRepository; // Repository til biblioteket
		private readonly int _informationLibraryId; // Basically det eneste bibliotek vi har (de virker bare bedre i forhold til vores Database på nuværende tidspunkt)
		private List<Document> _allDocuments = new List<Document>(); // Alle bibliotekets dokumenter. Hentes én gang, og filtrering og sider sker herfra
		private const int PageSize = 5; // Antal dokumenter pr. side

		// Constructor
		public InformationLibraryViewModel(IInformationLibraryRepository informationLibraryRepository, int informationLibraryId)
		{
			_informationLibraryRepository = informationLibraryRepository; // Gemmer repository
			_informationLibraryId = informationLibraryId; // Gemmer på selve biblo
			LoadDocuments(); // Henter dokumenterne så snart vi er inde på biblo
			OpenDocumentCommand = new RelayCommand(document => ExecuteOpenDocument(document)); // Klik på et dokument i listen
			CreateDocumentCommand = new RelayCommand(_ => ExecuteCreateDocument()); // Knappen "Opret dokument"
			PreviousPageCommand = new RelayCommand(_ => ExecutePreviousPage(), _ => CurrentPage > 1); // Forrige side. Kan kun bruges, hvis vi ikke er på side 1
			NextPageCommand = new RelayCommand(_ => ExecuteNextPage(), _ => CurrentPage < TotalPages); // Næste side. Kan kun bruges, hvis der er flere sider
			BackCommand = new RelayCommand(_ => ExecuteBack()); // Tilbage-knappen

		}


		// Properties
		public ObservableCollection<Document> PagedDocuments { get; } = new ObservableCollection<Document>(); // Dokumenterne på den side brugeren er på

		public ObservableCollection<string> DocumentTypeList { get; } = new ObservableCollection<string>(); // Dropdown
		public ObservableCollection<string> LegalAreaList { get; } = new ObservableCollection<string>(); // Dropdown
		public ObservableCollection<string> LegalSourceList { get; } = new ObservableCollection<string>(); // Dropdown
		public ObservableCollection<string> StatusList { get; } = new ObservableCollection<string> { "Alle", "Gældende", "Ophævet" }; // Dropdown

		private int _currentPage = 1;
		public int CurrentPage // Den side brugeren er på
		{
			get => _currentPage;
			set
			{
				_currentPage = value;
				OnPropertyChanged();
				OnPropertyChanged(nameof(PageText)); // Sidetallets tekst
			}
		}

		private int _totalPages = 1;
		public int TotalPages // Hvor mange sider der er i alt
		{
			get => _totalPages;
			set
			{
				_totalPages = value;
				OnPropertyChanged();
				OnPropertyChanged(nameof(PageText));
			}
		}

		public string PageText => "Side " + CurrentPage + " af " + TotalPages; // Teksten under listen

		private int _resultCount;
		public int ResultCount // Antal dokumenter, der hører under de filtrer som brugeren vælger
		{
			get => _resultCount;
			set
			{
				_resultCount = value;
				OnPropertyChanged();
			}
		}


		private string _searchText = string.Empty;
		public string SearchText // Teksten, brugeren søger efter. Filtrerer med det samme
		{
			get => _searchText;
			set
			{
				_searchText = value;
				OnPropertyChanged();
				CurrentPage = 1; // Når filteret ændres, starter vi forfra på side 1
				ApplyFilters();
			}
		}

		private string _selectedDocumentType = "Alle";
		public string SelectedDocumentType // Valgt dokumenttype i dropdown
		{
			get => _selectedDocumentType;
			set
			{
				_selectedDocumentType = value;
				OnPropertyChanged();
				CurrentPage = 1;
				ApplyFilters();
			}
		}

		private string _selectedLegalArea = "Alle";
		public string SelectedLegalArea // Valgt retsområde i dropdown
		{
			get => _selectedLegalArea;
			set
			{
				_selectedLegalArea = value;
				OnPropertyChanged();
				CurrentPage = 1;
				ApplyFilters();
			}
		}

		private string _selectedLegalSource = "Alle";
		public string SelectedLegalSource // Valgt retskilde i dropdown
		{
			get => _selectedLegalSource;
			set
			{
				_selectedLegalSource = value;
				OnPropertyChanged();
				CurrentPage = 1;
				ApplyFilters();
			}
		}

		private string _selectedStatus = "Alle";
		public string SelectedStatus // Valgt status i dropdown
		{
			get => _selectedStatus;
			set
			{
				_selectedStatus = value;
				OnPropertyChanged();
				CurrentPage = 1;
				ApplyFilters();
			}
		}


		// Commands
		public ICommand OpenDocumentCommand { get; }
		public ICommand CreateDocumentCommand { get; }
		public ICommand PreviousPageCommand { get; }
		public ICommand NextPageCommand { get; }
		public ICommand BackCommand { get; }

		// Events
		public event EventHandler<Document>? DocumentRequested; // Melder, at et dokument skal åbnes (dokumentet sendes med)
		public event EventHandler? CreateDocumentRequested; // Melder, at brugeren vil oprette et dokument
		public event EventHandler? BackRequested; // Melder, at brugeren vil tilbage

		// Methods
		private void LoadDocuments() // Henter bibliotekets dokumenter og viser den første side
		{
			InformationLibrary? library = _informationLibraryRepository.GetById(_informationLibraryId); // Henter biblioteket. null, hvis det ikke findes

			if (library != null) // Kun hvis biblioteket findes
			{
				_allDocuments = library.GetDocuments(); // Gemmer alle dokumenter
			}

			BuildFilterLists(); // Laver valgmulighederne til dropdowns
			ApplyFilters(); // Viser den første side
		}

		private void BuildFilterLists() // Fylder dropdowns med de værdier, der findes i dokumenterne
		{
			DocumentTypeList.Clear();
			LegalAreaList.Clear();
			LegalSourceList.Clear();

			DocumentTypeList.Add("Alle"); // Alle-valget er altid indsat i dropdowns
			LegalAreaList.Add("Alle");
			LegalSourceList.Add("Alle");

			foreach (Document document in _allDocuments)
			{
				if (!DocumentTypeList.Contains(document.DocumentCategory)) // Kun hvis værdien ikke allerede er på listen
				{
					DocumentTypeList.Add(document.DocumentCategory);
				}

				if (!LegalAreaList.Contains(document.LegalArea))
				{
					LegalAreaList.Add(document.LegalArea);
				}

				if (!LegalSourceList.Contains(document.LegalSource))
				{
					LegalSourceList.Add(document.LegalSource);
				}
			}
		}

		private bool MatchesFilters(Document document) // Tjekker, om et dokument passer til alle filtrene
		{
			if (SearchText != string.Empty) // Kun hvis der er skrevet noget i søgefeltet
			{
				bool inTitle = document.Title.Contains(SearchText, StringComparison.OrdinalIgnoreCase); // Ignorerer store/små bogstaver
				bool inSummary = document.Summary.Contains(SearchText, StringComparison.OrdinalIgnoreCase);

				if (!inTitle && !inSummary) // Søgeteksten skal findes i titel eller resume
				{
					return false;
				}
			}

			if (SelectedDocumentType != "Alle" && document.DocumentCategory != SelectedDocumentType)
			{
				return false;
			}

			if (SelectedLegalArea != "Alle" && document.LegalArea != SelectedLegalArea)
			{
				return false;
			}

			if (SelectedLegalSource != "Alle" && document.LegalSource != SelectedLegalSource)
			{
				return false;
			}

			if (SelectedStatus == "Gældende" && document.DocumentStatus != DocumentStatus.Active)
			{
				return false;
			}

			if (SelectedStatus == "Ophævet" && document.DocumentStatus != DocumentStatus.Repealed)
			{
				return false;
			}

			return true; // Dokumentet passede til alle filtre
		}

		private void ApplyFilters() // Finder de dokumenter, der passer til filtrene, og viser den aktuelle side
		{
			List<Document> filtered = new List<Document>(); // De dokumenter, der passer til de valgte filtrer

			foreach (Document document in _allDocuments)
			{
				if (MatchesFilters(document))
				{
					filtered.Add(document);
				}
			}

			ResultCount = filtered.Count;

			int pages = filtered.Count / PageSize;
			if (filtered.Count % PageSize != 0) // Hvis der er dokumenter tilovers, skal der en ekstra side til
			{
				pages++;
			}

			if (pages == 0) // Altid mindst en side, selv uden resultater -- Vi kan evt. også denne for BlankSpace
			{
				pages = 1;
			}

			TotalPages = pages;

			if (CurrentPage > TotalPages) // Hvis vi står på en side, der ikke findes længere
			{
				CurrentPage = TotalPages;
			}

			PagedDocuments.Clear(); // Fjerner den gamle side

			int start = (CurrentPage - 1) * PageSize; // Første dokument på siden

			for (int i = start; i < start + PageSize && i < filtered.Count; i++) // Højst 5 dokumenter -- Kunne i teorien være hvad som helst, tænkte at 5 var et fint benchmark.
			{
				PagedDocuments.Add(filtered[i]);
			}
		}


		private void ExecuteOpenDocument(object? parameter) // Melder det valgte dokument videre
		{
			if (parameter is Document document) // Tjekker, at det vi fik, faktisk er et dokument
			{
				DocumentRequested?.Invoke(this, document); // Sender dokumentet videre til dem, der lytter
			}
		}

		private void ExecuteCreateDocument() // Melder, at brugeren vil oprette et dokument
		{
			CreateDocumentRequested?.Invoke(this, EventArgs.Empty);
		}

		private void ExecutePreviousPage() // Går en side tilbage
		{
			CurrentPage = CurrentPage - 1;
			ApplyFilters(); // Viser den nye side
		}

		private void ExecuteNextPage() // Går en side frem
		{
			CurrentPage = CurrentPage + 1;
			ApplyFilters();
		}

		private void ExecuteBack() // Melder, at brugeren vil tilbage
		{
			BackRequested?.Invoke(this, EventArgs.Empty);
		}
	}
}
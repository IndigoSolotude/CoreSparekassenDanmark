using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Core.Commands;
using Core.Models;
using Core.Repositories;

namespace Core.ViewModels
{
	public class DashboardViewModel : ViewModelBase
	{
		// Fields
		private readonly INewsRepository _newsRepository; // Repository til nyheder
		private readonly IInformationLibraryRepository _informationLibraryRepository; // Repository til biblioteket
		private readonly int _informationLibraryId; // Biblioteket, dokumenterne hentes fra
		private List<News> _allNews = new List<News>(); // Alle nyheder. Hentes en gang, og filtrering sker herfra
		private List<Document> _allDocuments = new List<Document>(); // Alle dokumenter. Hentes én gang, og filtrering sker herfra

		// Constructor
		public DashboardViewModel(INewsRepository newsRepository, IInformationLibraryRepository informationLibraryRepository, int informationLibraryId)
		{
			_newsRepository = newsRepository; // Gemmer repository til nyheder
			_informationLibraryRepository = informationLibraryRepository; // Gemmer repository til biblioteket
			_informationLibraryId = informationLibraryId; // Gemmer id'et på biblioteket
			SearchCustomerCommand = new RelayCommand(_ => ExecuteSearchCustomer(), _ => !string.IsNullOrWhiteSpace(SearchText)); // "Søg"-knappen. Kan kun bruges, når der er skrevet noget
			OpenCreateNewsCommand = new RelayCommand(_ => ExecuteOpenCreateNews()); // "Opret nyhed"-knappen
			CloseNewsCommand = new RelayCommand(_ => ExecuteCloseNews()); // Lukker den åbne nyhed
			DeleteNewsCommand = new RelayCommand(_ => ExecuteDeleteNews(), _ => SelectedNews != null); // Sletter den åbne nyhed
			OpenDocumentCommand = new RelayCommand(parameter => ExecuteOpenDocument(parameter as Document)); // Åbner det valgte dokument
			OpenLibraryCommand = new RelayCommand(_ => ExecuteOpenLibrary()); 
			OpenCreateDocumentCommand = new RelayCommand(_ => ExecuteOpenCreateDocument()); // "Opret dokument"-knappen
			try
			{
				_allNews = _newsRepository.GetAll(); // Henter alle nyheder fra databasen
				CategoryList = _newsRepository.GetCategories(); // Henter kategorierne til dropdownen
				ApplyNewsFilter(); // Fylder NewsList 
				LoadDocuments(); // Henter dokumenterne og laver kategorilisten
				ApplyDocumentFilter(); // Fylder DocumentList 
			}
			catch (Exception) 
			{
				ErrorMessage = "Nyheder og dokumenter kunne ikke hentes. Prøv igen senere."; // Hvis databasen går ned af en eller anden årsag
			}
		}

		// Properties
		private string _searchText = string.Empty;
		public string SearchText // Teksten i kundesøgningen (CPR, telefon eller navn)
		{
			get => _searchText;
			set { _searchText = value; OnPropertyChanged(); }
		}

		public ObservableCollection<News> NewsList { get; } = new ObservableCollection<News>(); // Nyhederne, der vises (efter filtrering)
		public List<NewsCategory> CategoryList { get; } = new List<NewsCategory>(); // Kategorierne til dropdownen 
		private NewsCategory? _selectedCategory; // null = alle kategorier
		public NewsCategory? SelectedCategory // Den valgte kategori. Filtrerer nyhederne med det samme
		{
			get => _selectedCategory;
			set { _selectedCategory = value; OnPropertyChanged(); ApplyNewsFilter(); }
		}

		private News? _selectedNews;
		public News? SelectedNews // Nyheden, der er åbnet. null = ingen er åbnet
		{
			get => _selectedNews;
			set { _selectedNews = value; OnPropertyChanged(); }
		}

		private string _errorMessage = string.Empty;
		public string ErrorMessage // Fejlbesked til brugeren, hvis en nyhed ikke kunne slettes
		{
			get => _errorMessage;
			set { _errorMessage = value; OnPropertyChanged(); }
		}

		public ObservableCollection<Document> DocumentList { get; } = new ObservableCollection<Document>(); // Dokumenterne, der vises (efter filtrering)
		public List<string> DocumentCategoryList { get; } = new List<string>(); // Kategorierne til dropdownen. Alle står først

		private string _selectedDocumentCategory = "Alle";
		public string SelectedDocumentCategory // Den valgte dokumentkategori. Filtrerer dokumenterne med det samme
		{
			get => _selectedDocumentCategory;
			set { _selectedDocumentCategory = value; OnPropertyChanged(); ApplyDocumentFilter(); }
		}

		// Commands
		public ICommand SearchCustomerCommand { get; } // Klokke: Der skal søges!
		public ICommand OpenCreateNewsCommand { get; } // Klokke - Der skal oprettes en News
		public ICommand CloseNewsCommand { get; } // Klokke - News skal lukkes
		public ICommand DeleteNewsCommand { get; } // Klokke: - News skal slettes
		public ICommand OpenDocumentCommand { get; } // Åbner et dokument (dokumentet kommer med som parameter)
		public ICommand OpenCreateDocumentCommand { get; } // "Opret dokument"-knappen
		public ICommand OpenLibraryCommand { get; } // "Se alle"-knappen til biblioteket

		// Events
		public event EventHandler<string>? CustomerSearchRequested; // Melder, at der skal søges efter en kunde
		public event EventHandler? CreateNewsRequested; // Melder, at brugeren vil oprette en nyhed
		public event EventHandler<Document>? DocumentRequested; // Melder, at et dokument skal åbnes (dokumentet sendes med)
		public event EventHandler? LibraryRequested; // Melder, at hele biblioteket skal åbnes
		public event EventHandler? CreateDocumentRequested; // Melder, at brugeren vil oprette et dokument

		// Methods
		private void ExecuteSearchCustomer() // Sender søgeteksten videre til kundesøgningen
		{
			CustomerSearchRequested?.Invoke(this, SearchText);
		}

		private void ExecuteOpenCreateNews()
		{
			CreateNewsRequested?.Invoke(this, EventArgs.Empty);
		}

		private void ExecuteCloseNews()
		{
			SelectedNews = null;
		}

		private void ExecuteDeleteNews() // Sletter den åbne nyhed i databasen og fjerner den fra listerne
		{
			if (SelectedNews == null)
			{
				return;
			}

			News news = SelectedNews; // Gemmer nyheden, for SelectedNews bliver tom, når den fjernes fra listen
			ErrorMessage = string.Empty;

			try
			{
				_newsRepository.Delete(news.NewsId);
				_allNews.Remove(news);
				NewsList.Remove(news);
				SelectedNews = null;
			}
			catch (Exception)
			{
				ErrorMessage = "Nyheden kunne ikke slettes. Prøv igen senere.";
			}
		}

		private void ApplyNewsFilter()
		{
			NewsList.Clear();
			foreach (News news in _allNews)
			{
				if (SelectedCategory == null || news.NewsCategoryId == SelectedCategory.NewsCategoryId)
				{
					NewsList.Add(news);
				}
			}
		}

		private void ExecuteOpenDocument(Document? document) // Melder, at et dokument skal åbnes
		{
			if (document != null)
			{
				DocumentRequested?.Invoke(this, document);
			}
		}

		private void ExecuteOpenCreateDocument() // Melder, at "Opret dokument" skal åbnes
		{
			CreateDocumentRequested?.Invoke(this, EventArgs.Empty);
		}

		private void ExecuteOpenLibrary() // Melder, at hele biblioteket skal åbnes
		{
			LibraryRequested?.Invoke(this, EventArgs.Empty);
		}

		private void LoadDocuments() // Henter dokumenterne fra biblioteket og laver kategorilisten
		{
			InformationLibrary? library = _informationLibraryRepository.GetById(_informationLibraryId);
			if (library != null)
			{
				_allDocuments = library.GetDocuments();
			}

			DocumentCategoryList.Add("Alle"); // "Alle" står først
			foreach (Document document in _allDocuments)
			{
				if (!DocumentCategoryList.Contains(document.DocumentCategory))
				{
					DocumentCategoryList.Add(document.DocumentCategory);
				}
			}
		}

		private void ApplyDocumentFilter() // Viser kun dokumenterne i den valgte kategori. "Alle" viser alle
		{
			DocumentList.Clear();
			foreach (Document document in _allDocuments)
			{
				if (SelectedDocumentCategory == "Alle" || document.DocumentCategory == SelectedDocumentCategory)
				{
					DocumentList.Add(document);
				}
			}
		}
	}
}
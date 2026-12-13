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
		private List<News> _allNews = new List<News>(); // Alle nyheder. Hentes én gang, og filtrering sker herfra
		private List<Document> _allDocuments = new List<Document>(); // Alle dokumenter. Hentes én gang, og filtrering sker herfra

		// Constructor
		public DashboardViewModel(INewsRepository newsRepository, IInformationLibraryRepository informationLibraryRepository, int informationLibraryId)
		{
			_newsRepository = newsRepository; // Gemmer repository til nyheder
			_informationLibraryRepository = informationLibraryRepository; // Gemmer repository til biblioteket
			_informationLibraryId = informationLibraryId; // Gemmer id'et på biblioteket
			SearchCustomerCommand = new RelayCommand(_ => ExecuteSearchCustomer(), _ => !string.IsNullOrWhiteSpace(SearchText)); // "Søg"-knappen. Kan kun bruges, når der er skrevet noget
		}

		// Properties
		private string _searchText = string.Empty;
		public string SearchText // Teksten i kundesøgningen (CPR, telefon eller navn)
		{
			get => _searchText;
			set { _searchText = value; OnPropertyChanged(); }
		}

		// Commands
		public ICommand SearchCustomerCommand { get; }

		// Events
		public event EventHandler<string>? CustomerSearchRequested; // Melder, at der skal søges efter en kunde (søgeteksten sendes med)

		// Methods
		private void ExecuteSearchCustomer() // Sender søgeteksten videre til kundesøgningen
		{
			CustomerSearchRequested?.Invoke(this, SearchText);
		}
	}
}
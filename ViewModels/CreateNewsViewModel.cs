using System;
using System.Collections.Generic;
using System.Windows.Input;
using Core.Commands;
using Core.Models;
using Core.Repositories;

namespace Core.ViewModels
{
	public class CreateNewsViewModel : ViewModelBase
	{
		// Fields
		private readonly INewsRepository _newsRepository;
		private readonly Employee _publisher;

		// Constructor
		public CreateNewsViewModel(INewsRepository newsRepository, Employee publisher)
		{
			_newsRepository = newsRepository; // Gemmer repository til nyheder
			_publisher = publisher; // Gemmer medarbejderen, der udgiver nyheden
			CategoryList = _newsRepository.GetCategories(); // Henter kategorierne til dropdownen fra databasen
			PostCommand = new RelayCommand(_ => ExecutePost(), _ => !string.IsNullOrWhiteSpace(Title) && SelectedCategory != null); // Post-knappen. Kan kun bruges med en titel og en valgt kategori
			CancelPostCommand = new RelayCommand(_ => ExecuteCancelPost()); // Annuller-knappen
			CloseReceiptCommand = new RelayCommand(_ => ExecuteCloseReceipt()); // Lukker kvitteringen efter oprettelsen
		}

		// Properties
		private string _title = string.Empty;
		public string Title
		{
			get => _title;
			set
			{
				_title = value;
				OnPropertyChanged();
			}
		}

		private string _content = string.Empty;
		public string Content
		{
			get => _content;
			set
			{
				_content = value;
				OnPropertyChanged();
			}
		}

		public List<NewsCategory> CategoryList { get; } // Valgmuligheder i kategori-dropdownen

		private NewsCategory? _selectedCategory;
		public NewsCategory? SelectedCategory // Den valgte kategori (tom, indtil brugeren vælger)
		{
			get => _selectedCategory;
			set
			{
				_selectedCategory = value;
				OnPropertyChanged();
			}
		}

		public DateTime CreatedDate { get; } = DateTime.Now; // Registreringsdato, sat når formularen åbnes

		public string PublisherName => _publisher.FirstName + " " + _publisher.LastName; // Udgiverens fulde navn, vist i formularen

		private bool _isReceiptVisible;
		public bool IsReceiptVisible // Styrer, om kvitteringen vises efter oprettelsen
		{
			get => _isReceiptVisible;
			set
			{
				_isReceiptVisible = value;
				OnPropertyChanged();
			}
		}

		private News? _createdNews;
		public News? CreatedNews // Den oprettede nyhed, vist på kvitteringen
		{
			get => _createdNews;
			set
			{
				_createdNews = value;
				OnPropertyChanged();
			}
		}

		private string _errorMessage = string.Empty;
		public string ErrorMessage // Fejlbesked som Viewet viser
		{
			get => _errorMessage;
			set
			{
				_errorMessage = value;
				OnPropertyChanged();
			}
		}

		// Commands
		public ICommand PostCommand { get; }
		public ICommand CancelPostCommand { get; }
		public ICommand CloseReceiptCommand { get; }

		// Events
		public event EventHandler<News>? NewsPosted; // Melder, at en nyhed er oprettet (sendes, når kvitteringen lukkes)
		public event EventHandler? CreateCancelled; // Melder, at brugeren annullerede

		// Methods
				private void ExecutePost() // Opretter nyheden i databasen og viser kvitteringen
		{
			ErrorMessage = string.Empty; // Fjerner en gammel fejlbesked

			if (SelectedCategory == null) // Sikkerhedstjek: uden kategori kan nyheden ikke oprettes
			{
				return;
			}

			try
			{
				News news = new News(0, SelectedCategory.NewsCategoryId, Title, Content, CreatedDate); // Laver nyheden med id 0 (databasen giver det rigtige id)
				_newsRepository.Add(news, _publisher.EmployeeId); // Gemmer nyheden og knytter udgiveren til den

				CreatedNews = news; // Gemmer nyheden til kvitteringen
				IsReceiptVisible = true; // Viser kvitteringen
			}
			catch (Exception) // Fx hvis databasen ikke kan nås
			{
				ErrorMessage = "Nyheden kunne ikke oprettes. Prøv igen senere.";
			}
		}

		private void ExecuteCancelPost() // Annullerer uden at gemme noget
		{
			CreateCancelled?.Invoke(this, EventArgs.Empty); // Sender beskeden til dem, der lytter
		}

		private void ExecuteCloseReceipt() // Lukker kvitteringen og melder, at nyheden er oprettet
		{
			IsReceiptVisible = false; // Skjuler kvitteringen

			if (CreatedNews != null) // Kun hvis der er en oprettet nyhed
			{
				NewsPosted?.Invoke(this, CreatedNews); // Sender nyheden videre til dem, der lytter
			}
		}
	}
}

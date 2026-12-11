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
			_newsRepository = newsRepository;
			_publisher = publisher;
			CategoryList = _newsRepository.GetCategories();
			PostCommand = new RelayCommand(_ => ExecutePost(), _ => !string.IsNullOrWhiteSpace(Title) && SelectedCategory != null);
			CancelPostCommand = new RelayCommand(_ => ExecuteCancelPost());
			CloseReceiptCommand = new RelayCommand(_ => ExecuteCloseReceipt());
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

		public List<NewsCategory> CategoryList { get; }

		private NewsCategory? _selectedCategory;
		public NewsCategory? SelectedCategory
		{
			get => _selectedCategory;
			set
			{
				_selectedCategory = value;
				OnPropertyChanged();
			}
		}

		public DateTime CreatedDate { get; } = DateTime.Now;

		public string PublisherName => _publisher.FirstName + " " + _publisher.LastName;

		private bool _isReceiptVisible;
		public bool IsReceiptVisible
		{
			get => _isReceiptVisible;
			set
			{
				_isReceiptVisible = value;
				OnPropertyChanged();
			}
		}

		private News? _createdNews;
		public News? CreatedNews
		{
			get => _createdNews;
			set
			{
				_createdNews = value;
				OnPropertyChanged();
			}
		}

		// Commands
		public ICommand PostCommand { get; }
		public ICommand CancelPostCommand { get; }
		public ICommand CloseReceiptCommand { get; }

		// Events
		public event EventHandler<News>? NewsPosted;
		public event EventHandler? CreateCancelled;

		// Methods
		private void ExecutePost()
		{
			if (SelectedCategory == null)
			{
				return;
			}

			News news = new News(0, SelectedCategory.NewsCategoryId, Title, Content, CreatedDate);
			_newsRepository.Add(news, _publisher.EmployeeId);

			CreatedNews = news;
			IsReceiptVisible = true;
		}

		private void ExecuteCancelPost()
		{
			CreateCancelled?.Invoke(this, EventArgs.Empty);
		}

		private void ExecuteCloseReceipt()
		{
			IsReceiptVisible = false;

			if (CreatedNews != null)
			{
				NewsPosted?.Invoke(this, CreatedNews);
			}
		}
	}
}

using Core.Repositories;
using Core.Commands;
using System.Windows.Input;
using Core.Models;
using System;

namespace Core.ViewModels
{
	public class MainViewModel : ViewModelBase
	{
		// Fields
		private readonly ICustomerRepository _customerRepository;
		private readonly IAccountRepository _accountRepository;
		private readonly ITransactionRepository _transactionRepository;
		private readonly ICaseRepository _caseRepository;
		private readonly IFollowUpEventRepository _followUpEventRepository;
		private readonly IFixedTransferRepository _fixedTransferRepository;
		private readonly IMeetingRepository _meetingRepository;
		private readonly INewsRepository _newsRepository;
		private readonly IInformationLibraryRepository _informationLibraryRepository;
		private readonly IEmployeeRepository _employeeRepository;
		private readonly int _informationLibraryId = 1; // 1 fordi vi kun har det ene library i Databasen -- Rakul og Noa: Snak lige angående denne logik
		private ViewModelBase? _currentViewModel;

		public ViewModelBase? CurrentViewModel
		{
			get => _currentViewModel;
			set
			{
				_currentViewModel = value;
				OnPropertyChanged();
			}
		}

		private bool _isLoggedIn;
		public bool IsLoggedIn
		{
			get => _isLoggedIn;
			set
			{
				_isLoggedIn = value;
				OnPropertyChanged();
			}
		}

		private Employee? _currentEmployee; // ? betyder, at der ikke står noget deri forinden et successfuldt LogIn

		public Employee? CurrentEmployee // Hvem der lige er logget ind
		{
			get => _currentEmployee;
			set
			{
				_currentEmployee = value;
				OnPropertyChanged();
			}
		}

		private ViewModelBase? _previousViewModel; // Dette Field "husker" hvilket View, der var navigeret væk fra; så hvis User trykker "Tilbage", navigeres man tilbage til tidligere View

		public ICommand NavigateCommand { get; } // get; er == {readOnly}
		public ICommand LogoutCommand { get; } // _ => ExecuteLogout() --- Dette betyder, at commanden får en parameter ind, men vælger at ignorerer den

		// Constructor
		public MainViewModel(
		   ICustomerRepository customerRepository,
		   IAccountRepository accountRepository,
		   ITransactionRepository transactionRepository,
		   ICaseRepository caseRepository,
		   IFollowUpEventRepository followUpEventRepository,
		   IFixedTransferRepository fixedTransferRepository,
		   IMeetingRepository meetingRepository,
		   INewsRepository newsRepository,
		   IInformationLibraryRepository informationLibraryRepository,
		   IEmployeeRepository employeeRepository)
		{
			_customerRepository = customerRepository;
			_accountRepository = accountRepository;
			_transactionRepository = transactionRepository;
			_caseRepository = caseRepository;
			_followUpEventRepository = followUpEventRepository;
			_fixedTransferRepository = fixedTransferRepository;
			_meetingRepository = meetingRepository;
			_newsRepository = newsRepository;
			_informationLibraryRepository = informationLibraryRepository;
			_employeeRepository = employeeRepository;
			NavigateCommand = new RelayCommand(ExecuteNavigate);
			LogoutCommand = new RelayCommand(_ => ExecuteLogout());
			var loginViewModel = new LoginViewModel(_employeeRepository);
			loginViewModel.LoginSucceeded += OnLoginSucceeded;
			CurrentViewModel = loginViewModel;
		}

		// Methods
		private void ExecuteNavigate(object? parameter) // object er typen (string, int etc) --- ? betyder, at den gerne må stå tom == null 
		{

		}

		private void ExecuteLogout()
		{

		}

		private void OnLoginSucceeded(object? sender, Employee employee)
		{
			CurrentEmployee = employee; // Husker hvem der er logget ind -- En af vores tre brugere
			IsLoggedIn = true;
			ShowDashboard(); // Dashboardet er første skærm efter login
		}


		private void ShowDashboard() // Viser dashboard (vores første side efter login)
		{
			var dashboardViewModel = new DashboardViewModel(_newsRepository, _informationLibraryRepository, _informationLibraryId);
			dashboardViewModel.CreateNewsRequested += OnCreateNewsRequested; // Klokke : Opret nyhed
			dashboardViewModel.CustomerSearchRequested += OnCustomerSearchRequested; // Klokke: Kundesøgning
			dashboardViewModel.LibraryRequested += OnLibraryRequested; // Klokke: Se hele biblioteket
			dashboardViewModel.DocumentRequested += OnDocumentRequested; // Klokke: Åbn et dokument
			dashboardViewModel.CreateDocumentRequested += OnCreateDocumentRequested; // Klokke: Opret dokument
			CurrentViewModel = dashboardViewModel;
		}

		private void OnCreateNewsRequested(object? sender, EventArgs e) // Dashboardet vil oprette en nyhed
		{
			ShowCreateNews();
		}

		private void ShowCreateNews() // Viser Opret nyhed
		{
			if (CurrentEmployee == null)
			{
				return; // Ingen er logget ind så der er ingen udgiver -- tænker umiddelbart, at denne er ret så overflødig?
			}

			var createNewsViewModel = new CreateNewsViewModel(_newsRepository, CurrentEmployee);
			createNewsViewModel.NewsPosted += OnNewsPosted; // Klokke: Nyheden er oprettet
			createNewsViewModel.CreateCancelled += OnCreateNewsCancelled; // Klokke: Brugeren annullerer
			CurrentViewModel = createNewsViewModel;
		}

		private void OnNewsPosted(object? sender, News news) // Nyheden er oprettet og programmet går tilbage til dashboardet
		{
			ShowDashboard();
		}

		private void OnCreateNewsCancelled(object? sender, EventArgs e) // Brugeren annulerer og programmet går tilbage til dashboardet
		{
			ShowDashboard();
		}

		private void OnCustomerSearchRequested(object? sender, string searchText) // Dashboardet vil søge efter en kunde (altså søgefeltet på vores Dashboard)
		{
			ShowCustomerSearch(searchText);
		}

		private void ShowCustomerSearch(string searchText) // Viser kundesøgningen med søgeteksten udfyldt
		{
			var customerSearchViewModel = new CustomerSearchViewModel(_customerRepository, searchText);
			customerSearchViewModel.BackRequested += OnCustomerSearchBack; // Klokke: Vil gerne tilbage, tak
			CurrentViewModel = customerSearchViewModel;
		}

		private void OnCustomerSearchBack(object? sender, EventArgs e) // Brugeren vil tilbage til dashboardet
		{
			ShowDashboard();
		}

		private void OnLibraryRequested(object? sender, EventArgs e) // Brugeren vil se hele biblioteket
		{
			ShowLibrary();
		}

		private void ShowLibrary() // Viser informationsbiblioteket
		{
			var libraryViewModel = new InformationLibraryViewModel(_informationLibraryRepository, _informationLibraryId);
			libraryViewModel.DocumentRequested += OnDocumentRequested; // Klokke: Et dokument skal åbnes
			libraryViewModel.BackRequested += OnLibraryBack; // Klokke: Tilbage
			libraryViewModel.CreateDocumentRequested += OnCreateDocumentRequested; // Klokke: Opret dokument
			CurrentViewModel = libraryViewModel;
		}

		private void OnLibraryBack(object? sender, EventArgs e) // Brugeren vil tilbage til dashboardet
		{
			ShowDashboard();
		}

		private void OnDocumentRequested(object? sender, Document document) // Et dokument skal åbnes (fra dashboardet eller biblioteket)
		{
			ShowDocument(document);
		}

		private void ShowDocument(Document document) // Viser et dokument
		{
			_previousViewModel = CurrentViewModel; // Husker skærmen brugeren kom fra
			var documentViewModel = new DocumentViewModel(document);
			documentViewModel.BackRequested += OnDocumentBack; // Klokke: Tilbage
			CurrentViewModel = documentViewModel;
		}

		private void OnDocumentBack(object? sender, EventArgs e) // Brugeren vil tilbage til den forrige skærm
		{
			CurrentViewModel = _previousViewModel;
		}

		private void OnCreateDocumentRequested(object? sender, EventArgs e) // Brugeren vil oprette et dokument (fra dashboardet eller biblioteket)
		{
			ShowCreateDocument();
		}

		private void ShowCreateDocument() // Viser Opret dokument
		{
			if (CurrentEmployee == null)
			{
				return; // Ingen er logget ind, så der er ingen udgiver
			}

			var createDocumentViewModel = new CreateDocumentViewModel(_informationLibraryRepository, _informationLibraryId, CurrentEmployee);
			createDocumentViewModel.DocumentCreated += OnDocumentCreated; // Klokke: Dokumentet er oprettet
			createDocumentViewModel.CreateCancelled += OnCreateDocumentCancelled; // Klokke: Brugeren annullerer
			CurrentViewModel = createDocumentViewModel;
		}

		private void OnDocumentCreated(object? sender, Document document) // Dokumentet er oprettet. Tilbage til dashboardet
		{
			ShowDashboard();
		}

		private void OnCreateDocumentCancelled(object? sender, EventArgs e) // Brugeren annullerede. Tilbage til dashboardet
		{
			ShowDashboard();
		}
	}
}


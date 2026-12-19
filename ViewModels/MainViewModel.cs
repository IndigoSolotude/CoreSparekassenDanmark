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
		private ICustomerRepository _customerRepository = null!; // Repositories oprettes først efter login (null! = "får en værdi, før de bruges")
		private IAccountRepository _accountRepository = null!;
		private ITransactionRepository _transactionRepository = null!;
		private ICaseRepository _caseRepository = null!;
		private IFixedTransferRepository _fixedTransferRepository = null!;
		private INewsRepository _newsRepository = null!;
		private IInformationLibraryRepository _informationLibraryRepository = null!;
		private IMeetingRepository _meetingRepository = null!;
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

		private ViewModelBase? _previousViewModel; // Dette Field "husker" hvilket View, der var navigeret væk fra; så hvis vores bruger trykker på tilbage-knappen navigeres man tilbage til tidligere view
		private Customer? _selectedCustomer; // Kunden brugeren arbejder med - det er basically programmet (mainviewmodel) som husker her

		public ICommand NavigateCommand { get; } // get; er == {readOnly}
		public ICommand LogoutCommand { get; } // _ => ExecuteLogout() --- Dette betyder, at commanden får en parameter ind, men vælger at ignorerer den

		// Constructor
		public MainViewModel()
		{
			NavigateCommand = new RelayCommand(ExecuteNavigate);
			LogoutCommand = new RelayCommand(_ => ExecuteLogout());
			ShowLogin(); // Første skærm er login
		}

		// Methods
		private void ExecuteNavigate(object? parameter) // object er typen (string, int etc) --- ? betyder, at den gerne må stå tom == null 
		{
			switch (parameter as string) // Menuens knap sender sit navn med
			{
				case "Dashboard":
					ShowDashboard();
					break;
				case "Kunder":
					ShowCustomerSearch(string.Empty); // Tom søgning = ingen tekst
					break;
				case "Bibliotek":
					ShowLibrary();
					break;
				case "Kalender":
					ShowCalendar();
					break;
			}
		}

		private void ExecuteLogout() // Logger ud og viser login igen
		{
			CurrentEmployee = null;
			IsLoggedIn = false;
			_selectedCustomer = null;
			ShowLogin();
		}

		private void ShowLogin() // Viser login-skærmen
		{
			var loginViewModel = new LoginViewModel();
			loginViewModel.LoginSucceeded += OnLoginSucceeded; // Klokke: Login lykkedes
			CurrentViewModel = loginViewModel;
		}

		private void OnLoginSucceeded(object? sender, Employee employee)
		{
			if (sender is LoginViewModel loginViewModel) // sender er den, der ringede med klokken, altså vores login
			{
				CreateRepositories(loginViewModel.ConnectionString, employee); // Forbindelsen er først gyldig nu, hvor login er lykkedes
			}

			CurrentEmployee = employee; // Husker hvem der er logget ind -- En af vores tre brugere
			IsLoggedIn = true;
			ShowDashboard(); // Dashboardet er første skærm efter login
		}

		private void CreateRepositories(string connectionString, Employee employee) // Opretter repositories, der bruger den indloggedes rettigheder
		{
			bool isTrainee = employee.Position == "Trainee"; // Praktikanten må kun se grundoplysninger om kunder
			_customerRepository = new SqlCustomerRepository(connectionString, isTrainee);
			_accountRepository = new SqlAccountRepository(connectionString, isTrainee);
			_transactionRepository = new SqlTransactionRepository(connectionString);
			_caseRepository = new SqlCaseRepository(connectionString, isTrainee);
			_fixedTransferRepository = new SqlFixedTransferRepository(connectionString);
			_newsRepository = new SqlNewsRepository(connectionString);
			_informationLibraryRepository = new SqlInformationLibraryRepository(connectionString);
			_meetingRepository = new SqlMeetingRepository(connectionString);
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
			customerSearchViewModel.CustomerSelected += OnCustomerSelected; // Klokke: En kunde er valgt
			CurrentViewModel = customerSearchViewModel;
		}

		private void OnCustomerSearchBack(object? sender, EventArgs e) // Brugeren vil tilbage til dashboardet
		{
			ShowDashboard();
		}

		private void OnCustomerSelected(object? sender, Customer customer) // Brugeren har valgt en kunde i søgningen
		{
			_selectedCustomer = customer; // Husker kunden så de næste skærme kan bruge den
			ShowCustomerOverview();
		}

		private void ShowCustomerOverview() // Viser kundeoversigten for den valgte kunde
		{
			if (_selectedCustomer == null)
			{
				return; // Ingen kunde er valgt
			}

			var customerOverviewViewModel = new CustomerOverviewViewModel(_selectedCustomer, _accountRepository, _caseRepository, _customerRepository, CurrentEmployee?.Position == "Trainee"); customerOverviewViewModel.AccountsRequested += OnAccountOverviewRequested; // Klokke: Vis konto
			customerOverviewViewModel.AvailableAmountRequested += OnAvailableAmountRequested; // Klokke: Vis rådighedsbeløb
			customerOverviewViewModel.AvailableAmountRequested += OnAvailableAmountRequested; // Klokke: Vis rådighedsbeløb
			customerOverviewViewModel.CasesRequested += OnCustomerCasesRequested; // Klokke: Vis kundens sager
			customerOverviewViewModel.CaseRequested += OnCaseRequested; // Klokke: Åbn en sag
			CurrentViewModel = customerOverviewViewModel;
			CurrentViewModel = customerOverviewViewModel;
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

		private void ShowCalendar() // Viser kalenderen
		{
			if (CurrentEmployee == null)
			{
				return;
			}

			CurrentViewModel = new CalendarViewModel(CurrentEmployee, _meetingRepository);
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
			var documentViewModel = new DocumentViewModel(document, _informationLibraryRepository);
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

		private void OnAccountOverviewRequested(object? sender, Customer customer) // Konto skal vises bruges af flere af vores views
		{
			ShowAccountOverview();
		}

		private void ShowAccountOverview() // Viser kundens konti
		{
			if (_selectedCustomer == null)
			{
				return; // Ingen kunde er valgt
			}

			var accountOverviewViewModel = new AccountOverviewViewModel(_selectedCustomer, _accountRepository, _transactionRepository);
			accountOverviewViewModel.BackRequested += OnBackToCustomerOverview; // Klokke: Tilbage
			accountOverviewViewModel.FixedTransfersRequested += OnFixedTransfersRequested; // Klokke: Faste overførsler
			accountOverviewViewModel.CreateTransferRequested += OnCreateTransferRequested; // Klokke: Hurtig overførsel
			CurrentViewModel = accountOverviewViewModel;
		}

		private void OnBackToCustomerOverview(object? sender, EventArgs e) // Tilbage til kundeoversigten bruges af flere af vores views
		{
			ShowCustomerOverview();
		}

		private void OnAvailableAmountRequested(object? sender, Customer customer) // Rådighedsbeløbet skal vises (bruges af to skærme)
		{
			ShowAvailableAmount();
		}

		private void ShowAvailableAmount() // Viser kundens rådighedsbeløb
		{
			if (_selectedCustomer == null)
			{
				return; // Ingen kunde er valgt
			}

			var availableAmountViewModel = new AvailableAmountViewModel(_selectedCustomer, _customerRepository);
			availableAmountViewModel.EditFinancialInfoRequested += OnEditFinancialInfoRequested; // Klokke: Rediger
			availableAmountViewModel.BackRequested += OnBackToCustomerOverview; // Klokke: Tilbage
			CurrentViewModel = availableAmountViewModel;
		}

		private void OnEditFinancialInfoRequested(object? sender, Customer customer) // Brugeren vil redigere kundens (objketet) økonomi - Vi holder det simpelt i forhold til hvad man kan redigerer
		{
			ShowEditFinancialInfo();
		}

		private void ShowEditFinancialInfo() // Viser Rediger økonomi
		{
			if (_selectedCustomer == null)
			{
				return; // Ingen kunde er valgt
			}

			var editFinancialInfoViewModel = new EditFinancialInfoViewModel(_selectedCustomer, _customerRepository);
			editFinancialInfoViewModel.BackRequested += OnBackToAvailableAmount; // Klokke: Tilbage
			editFinancialInfoViewModel.AccountOverviewRequested += OnAccountOverviewRequested; // Klokke: Vis konto
			CurrentViewModel = editFinancialInfoViewModel;
		}

		private void OnBackToAvailableAmount(object? sender, EventArgs e) // Tilbage til rådighedsbeløbet
		{
			ShowAvailableAmount();
		}

		private void OnFixedTransfersRequested(object? sender, Account account) // Brugeren vil se faste overførsler for en konto
		{
			if (_selectedCustomer == null || CurrentEmployee == null)
			{
				return; // Ingen kunde eller medarbejder
			}

			var fixedTransfersViewModel = new FixedTransfersViewModel(_selectedCustomer, CurrentEmployee, account, _accountRepository, _fixedTransferRepository);
			fixedTransfersViewModel.BackRequested += OnBackToAccountOverview; // Klokke: Tilbage
			fixedTransfersViewModel.AccountOverviewRequested += OnAccountOverviewRequested; // Klokke: Vis konti
			CurrentViewModel = fixedTransfersViewModel;
		}

		private void OnCreateTransferRequested(object? sender, Account account) // Brugeren vil lave en hurtig overførsel fra en konto (altså vores quickTransfer)
		{
			if (_selectedCustomer == null || CurrentEmployee == null)
			{
				return; // Ingen kunde eller medarbejder
			}

			var createQuickTransferViewModel = new CreateQuickTransferViewModel(_selectedCustomer, CurrentEmployee, account, _accountRepository, _transactionRepository);
			createQuickTransferViewModel.BackRequested += OnBackToAccountOverview; // Klokke: Tilbage
			createQuickTransferViewModel.AccountOverviewRequested += OnAccountOverviewRequested; // Klokke: Vis konti
			CurrentViewModel = createQuickTransferViewModel;
		}

		private void OnBackToAccountOverview(object? sender, EventArgs e) // Tilbage til kontooversigten (bruges af to skærme)
		{
			ShowAccountOverview();
		}

		private void OnCustomerCasesRequested(object? sender, Customer customer) // Brugeren vil se kundens sager
		{
			ShowCustomerCases();
		}

		private void ShowCustomerCases() // Viser kundens sager
		{
			if (_selectedCustomer == null)
			{
				return; // Ingen kunde er valgt
			}

			var customerCasesViewModel = new CustomerCasesViewModel(_selectedCustomer, _caseRepository);
			customerCasesViewModel.CaseRequested += OnCaseRequested; // Klokke: Åbn en sag
			customerCasesViewModel.CreateCaseRequested += OnCreateCaseRequested; // Klokke: Opret sag
			customerCasesViewModel.BackRequested += OnBackToCustomerOverview; // Klokke: Tilbage
			CurrentViewModel = customerCasesViewModel;
		}

		private void OnCaseRequested(object? sender, Case customerCase) // En sag skal åbnes 
		{
			ShowCase(customerCase);
		}

		private void ShowCase(Case customerCase) // Viser én sag
		{
			if (_selectedCustomer == null)
			{
				return; // Ingen kunde er valgt
			}

			Employee? createdBy = null; // Vi kender kun navnet

			if (CurrentEmployee != null && customerCase.EmployeeId == CurrentEmployee.EmployeeId)
			{
				createdBy = CurrentEmployee;
			}

			_previousViewModel = CurrentViewModel; // Husker skærmen brugeren kom fra
			var caseViewModel = new CaseViewModel(customerCase, _selectedCustomer, createdBy, _caseRepository, CurrentEmployee?.Position == "Trainee"); caseViewModel.BackRequested += OnCaseBack; // Klokke: Tilbage
			CurrentViewModel = caseViewModel;
		}

		private void OnCaseBack(object? sender, EventArgs e) // Brugeren vil tilbage til den forrige skærm
		{
			CurrentViewModel = _previousViewModel;
		}

		private void OnCreateCaseRequested(object? sender, Customer customer) // Brugeren vil oprette en sag for kunden
		{
			ShowCreateCase(customer);
		}

		private void ShowCreateCase(Customer customer) // Viser Opret sag med kunden valgt på forhånd
		{
			if (CurrentEmployee == null)
			{
				return; // Ingen er logget ind
			}

			var createCaseViewModel = new CreateCaseViewModel(_caseRepository, _customerRepository, CurrentEmployee, customer);
			createCaseViewModel.DashboardRequested += OnCreateCaseDashboard; // Klokke: Tilbage til dashboardet
			CurrentViewModel = createCaseViewModel;
		}

		private void OnCreateCaseDashboard(object? sender, EventArgs e) // Kvitteringen
		{
			ShowDashboard();
		}
	}
}
	


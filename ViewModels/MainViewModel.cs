using Core.Repositories;
using Core.Commands;
using System.Windows.Input;
using Core.Models;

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

		private void ExecuteNavigate(object? parameter) // object er typen (string, int etc) --- ? betyder, at den gerne må stå tom == null 
		{

		}

		private void ExecuteLogout()
		{

		}

		private void OnLoginSucceeded(object? sender, Employee employee)
		{
			CurrentEmployee = employee;
			IsLoggedIn = true;
			// Senere: vis DashboardViewModel her, da det er første View i hele processen
		}
	}
}
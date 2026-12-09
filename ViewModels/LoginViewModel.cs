using Core.Repositories;
using Core.Commands;
using System.Windows.Input;
using Core.Models;

namespace Core.ViewModels
{
	public class LoginViewModel : ViewModelBase
	{
		private readonly IEmployeeRepository _employeeRepository;

		private string _username = string.Empty;
		private string _password = string.Empty;
		private string _errorMessage = string.Empty;
		
		public string Username
		{
			get => _username;
			set
			{
				_username = value;
				OnPropertyChanged();
			}
		}

		public string Password
		{
			get => _password;
			set
			{
				_password = value;
				OnPropertyChanged();
			}
		}

		public string ErrorMessage
		{
			get => _errorMessage;
			set
			{
				_errorMessage = value;
				OnPropertyChanged();
			}
		}

		public ICommand LoginCommand { get; } // Det er Login-Knappen
		public event EventHandler<Employee>? LoginSucceeded;

		public LoginViewModel(IEmployeeRepository employeeRepository)
		{
			_employeeRepository = employeeRepository;
			LoginCommand = new RelayCommand(_ => ExecuteLogin());
		}


		private void ExecuteLogin() // Metoden, der foretager Login efter tryk på knappen
		{
			Employee? employee = _employeeRepository.GetByUsername(Username); // Beder repositoryet finde medarbejderen med det brugernavn, der står i feltet

			if (employee != null && employee.VerifyPassword(Password)) // != null spørger Employee, om adgangskoden passer til hashen --- employee.VerifyPassword(Password) spørger Employee, om adgangskoden passer til hashen
			{
				ErrorMessage = string.Empty;
				LoginSucceeded?.Invoke(this, employee);
			}
			else
			{
				ErrorMessage = "Forkert brugernavn eller adgangskode"; // Hvis employee ikke kan findes
			}
		}
	}
}
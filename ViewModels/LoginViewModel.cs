using System.Windows.Input;
using Core.Commands;
using Core.Models;
using Core.Repositories;
using Microsoft.Data.SqlClient;

namespace Core.ViewModels
{
	public class LoginViewModel : ViewModelBase
	{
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
		public string ConnectionString { get; private set; } = string.Empty; // Forbindelsen til databasen - virker kun hvis login er korrekt

		public event EventHandler<Employee>? LoginSucceeded;

		public LoginViewModel()
		{
			LoginCommand = new RelayCommand(_ => ExecuteLogin());
		}


		private void ExecuteLogin() // Metoden, der foretager Login efter tryk på knappen
		{
			string connectionString = "Server=localhost;Database=SparekassenDB;User Id=" + Username + ";Password=" + Password + ";TrustServerCertificate=True"; // Vores tre brugeroller basically

			try
			{
				SqlEmployeeRepository employeeRepository = new SqlEmployeeRepository(connectionString);
				Employee? employee = employeeRepository.GetCurrentEmployee(); // Fejler hvis SQL Server afviser brugernavn og kode

				if (employee != null)
				{
					ErrorMessage = string.Empty;
					ConnectionString = connectionString; // Gemmes så MainViewModel kan lave de andre repositories
					LoginSucceeded?.Invoke(this, employee);
				}
			}
			catch (SqlException)
			{
				ErrorMessage = "Forkert brugernavn eller adgangskode"; // SqlException "griber" og poster en fejlbesked hvis der er et login der ikke er i vores Database
			}
		}
	}
}
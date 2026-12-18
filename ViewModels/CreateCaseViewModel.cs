using System;
using System.Collections.Generic;
using System.Windows.Input;
using Core.Commands;
using Core.Models;
using Core.Repositories;

namespace Core.ViewModels
{
	public class CreateCaseViewModel : ViewModelBase
	{
		private readonly ICaseRepository _caseRepository;
		private readonly ICustomerRepository _customerRepository;
		private readonly Employee _creator; // Medarbejderen, der opretter sagen

		// Kundesøgning
		private string _customerSearchText = string.Empty;
		public string CustomerSearchText
		{
			get => _customerSearchText;
			set { _customerSearchText = value; OnPropertyChanged(); }
		}

		private Customer? _selectedCustomer;
		public Customer? SelectedCustomer
		{
			get => _selectedCustomer;
			set
			{
				_selectedCustomer = value;
				OnPropertyChanged();
				OnPropertyChanged(nameof(MaskedSSN));
			}
		}

		// Viser kun fødselsdatoen af CPR-nummeret, fx "120585-****"
		public string MaskedSSN
		{
			get
			{
				if (SelectedCustomer == null || SelectedCustomer.SSN.Length < 6)
				{
					return string.Empty;
				}

				return SelectedCustomer.SSN.Substring(0, 6) + "-****";
			}
		}

		// Sagens tekstfelter
		private string _caseName = string.Empty;
		public string CaseName
		{
			get => _caseName;
			set { _caseName = value; OnPropertyChanged(); }
		}

		private string _caseDescription = string.Empty;
		public string CaseDescription
		{
			get => _caseDescription;
			set { _caseDescription = value; OnPropertyChanged(); }
		}

		private string _notes = string.Empty;
		public string Notes
		{
			get => _notes;
			set { _notes = value; OnPropertyChanged(); }
		}

		// Afdelinger (navnene fra enum AssignedDepartment)
		public List<string> DepartmentList { get; } = new List<string>();

		private string _selectedDepartment = string.Empty;
		public string SelectedDepartment
		{
			get => _selectedDepartment;
			set
			{
				_selectedDepartment = value;
				OnPropertyChanged();

				if (value == string.Empty)
				{
					SendButtonText = "Send til afdeling";
				}
				else
				{
					SendButtonText = "Send til " + value;
				}
			}
		}

		private string _sendButtonText = "Send til afdeling";
		public string SendButtonText
		{
			get => _sendButtonText;
			set { _sendButtonText = value; OnPropertyChanged(); }
		}

		// Datoer
		private DateTime _dueDate;
		public DateTime DueDate
		{
			get => _dueDate;
			set { _dueDate = value; OnPropertyChanged(); }
		}

		public DateTime CreatedDate { get; }

		// Kvitteringen 
		private Case? _createdCase;
		public Case? CreatedCase
		{
			get => _createdCase;
			set { _createdCase = value; OnPropertyChanged(); }
		}

		private bool _isCaseCreatedPopupVisible;
		public bool IsCaseCreatedPopupVisible
		{
			get => _isCaseCreatedPopupVisible;
			set { _isCaseCreatedPopupVisible = value; OnPropertyChanged(); }
		}

		// Fejlbesked til brugeren
		private string _errorMessage = string.Empty;
		public string ErrorMessage
		{
			get => _errorMessage;
			set { _errorMessage = value; OnPropertyChanged(); }
		}

		public ICommand SearchCustomerCommand { get; }
		public ICommand SendToTaskOverviewCommand { get; }
		public ICommand SendToDepartmentCommand { get; }
		public ICommand ClosePopupCommand { get; }
		public ICommand GoToDashboardCommand { get; }

		public event EventHandler? DashboardRequested;

		public CreateCaseViewModel(ICaseRepository caseRepository, ICustomerRepository customerRepository, Employee creator, Customer? customer)
		{
			_caseRepository = caseRepository;
			_customerRepository = customerRepository;
			_creator = creator;
			SelectedCustomer = customer;

			foreach (string name in Enum.GetNames(typeof(AssignedDepartment)))
			{
				DepartmentList.Add(name);
			}

			CreatedDate = DateTime.Now;
			DueDate = DateTime.Today.AddDays(14);

			SearchCustomerCommand = new RelayCommand(_ => ExecuteSearchCustomer(), _ => CustomerSearchText != string.Empty);
			SendToTaskOverviewCommand = new RelayCommand(_ => SaveCase(null), _ => CanSendCase());
			SendToDepartmentCommand = new RelayCommand(_ => ExecuteSendToDepartment(), _ => CanSendCase() && SelectedDepartment != string.Empty);
			ClosePopupCommand = new RelayCommand(_ => ExecuteClosePopup());
			GoToDashboardCommand = new RelayCommand(_ => ExecuteGoToDashboard());
		}

		// Tager den første kunde der matcher søgningen
		private void ExecuteSearchCustomer()
		{
			ErrorMessage = string.Empty;

			try
			{
				List<Customer> result = _customerRepository.Search(CustomerSearchText);

				if (result.Count > 0)
				{
					SelectedCustomer = result[0];
				}
				else
				{
					SelectedCustomer = null;
					ErrorMessage = "Ingen kunder fundet.";
				}
			}
			catch (Exception)
			{
				ErrorMessage = "Kunden kunne ikke findes. Prøv igen senere.";
			}
		}

		private void ExecuteSendToDepartment()
		{
			AssignedDepartment department = Enum.Parse<AssignedDepartment>(SelectedDepartment);
			SaveCase(department);
		}

		// Fælles for de to send-knapper
		private void SaveCase(AssignedDepartment? department)
		{
			ErrorMessage = string.Empty;

			if (SelectedCustomer == null)
			{
				return;
			}

			Case newCase = new Case(0, SelectedCustomer.CustomerId, _creator.EmployeeId, CaseName, CaseDescription, Notes, CreatedDate, null, "New", department, DueDate);

			try
			{
				_caseRepository.Add(newCase);
				CreatedCase = newCase;
				IsCaseCreatedPopupVisible = true;
			}
			catch (Exception)
			{
				ErrorMessage = "Sagen kunne ikke oprettes. Prøv igen senere.";
			}
		}

		private void ExecuteClosePopup()
		{
			IsCaseCreatedPopupVisible = false;
			CaseName = string.Empty;
			CaseDescription = string.Empty;
			Notes = string.Empty;
			SelectedDepartment = string.Empty;
			DueDate = DateTime.Today.AddDays(14);
		}

		private void ExecuteGoToDashboard()
		{
			ExecuteClosePopup();
			DashboardRequested?.Invoke(this, EventArgs.Empty);
		}

		private bool CanSendCase()
		{
			return SelectedCustomer != null && CaseName != string.Empty;
		}
	}
}
using Core.Commands;
using Core.Models;
using Core.Repositories;
using System;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace Core.ViewModels
{
    public class CustomerOverviewViewModel : ViewModelBase
    {
        // ---------- FELTER ----------
        private readonly IAccountRepository _accountRepository;
        private readonly ICaseRepository _caseRepository;
        private readonly ICustomerRepository _customerRepository;

        // ---------- PROPERTIES ----------
        public Customer Customer { get; }
        public bool ShowDetails { get; } // Til Trainee

        public string MaskedSSN
        {
            get { return Customer.SSN.Length >= 6 ? Customer.SSN.Substring(0, 6) + "-****" : string.Empty; } // ? I stedet for en if/else statement.
        }

        public ObservableCollection<Account> AccountList { get; set; } = new ObservableCollection<Account>();
        public ObservableCollection<Case> CaseList { get; set; } = new ObservableCollection<Case>();

        private decimal _availableAmount;
        public decimal AvailableAmount
        {
            get { return _availableAmount; }
            set
            {
                _availableAmount = value;
                OnPropertyChanged();
            }
        }

        // ---------- COMMANDS ----------
        public ICommand OpenAccountsCommand { get; }
        public ICommand OpenAvailableAmountCommand { get; }
        public ICommand OpenCaseCommand { get; }
        public ICommand OpenCasesCommand { get; }
        // NICE TO HAVE HVIS VI NÅR DET: OpenInvestmentCommand, OpenPensionCommand, OpenFamilyGroupCommand

        // ---------- EVENTS ----------
        public event EventHandler<Customer>? AccountsRequested;
        public event EventHandler<Customer>? AvailableAmountRequested;
        public event EventHandler<Case>? CaseRequested;
        public event EventHandler<Customer>? CasesRequested;
		// NICE TO HAVE HVIS VI NÅR DET: InvestmentRequested, PensionRequested, FamilyGroupRequested (alle EventHandler<Customer>)

		// ---------- CONSTRUCTOR ----------
		public CustomerOverviewViewModel(Customer customer, IAccountRepository accountRepository, ICaseRepository caseRepository, ICustomerRepository customerRepository, bool isTrainee)
		{
			Customer = customer;
			ShowDetails = !isTrainee;
			_accountRepository = accountRepository;
            _caseRepository = caseRepository;
            _customerRepository = customerRepository;

            OpenAccountsCommand = new RelayCommand(_ => ExecuteOpenAccounts());
            OpenAvailableAmountCommand = new RelayCommand(_ => ExecuteOpenAvailableAmount());
            OpenCaseCommand = new RelayCommand(parameter =>
            {
                if (parameter is Case customerCase)
                {
                    ExecuteOpenCase(customerCase);
                }
            });
            OpenCasesCommand = new RelayCommand(_ => ExecuteOpenCases());

            LoadAccounts();
            if (ShowDetails) // Vores praktikant/trainee må ikke læse rådighedsbeløb
            {
                LoadAvailableAmount();
            }
            LoadCases();
        }

        // ---------- METODER ----------
        private void LoadAccounts()
        {
            AccountList.Clear();

            foreach(Account account in _accountRepository.GetByCustomerId(Customer.CustomerId))
            {
                AccountList.Add(account);
            }
        }

        private void LoadAvailableAmount()
        {
            AvailableAmount? financialInfo =
                _customerRepository.GetAvailableAmount(Customer.CustomerId);
            if (financialInfo != null)
            {
                AvailableAmount = financialInfo.CalculateAvailableAmount();
            }
        }

        private void LoadCases()
        {
            CaseList.Clear();

            foreach(Case customerCase in _caseRepository.GetByCustomerId(Customer.CustomerId))
            {
                CaseList.Add(customerCase);
            }
        }

        private void ExecuteOpenAccounts()
        {
            AccountsRequested?.Invoke(this, Customer);
        }

        private void ExecuteOpenAvailableAmount()
        {
            AvailableAmountRequested?.Invoke(this, Customer);
        }

        private void ExecuteOpenCase(Case customerCase)
        {
            CaseRequested?.Invoke(this, customerCase);
        }

        private void ExecuteOpenCases()
        {
            CasesRequested?.Invoke(this, Customer);
        }
    }
}

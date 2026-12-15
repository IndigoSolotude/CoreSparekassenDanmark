using Core.Commands;
using Core.Models;
using Core.Repositories;
using System;
using System.Windows.Input;

namespace Core.ViewModels
{
    public class EditFinancialInfoViewModel : ViewModelBase
    {
        // ------ FELTER ------
        private readonly ICustomerRepository _customerRepository;
        private readonly AvailableAmount _financialInfo;

        // ------ PROPERTIES ------
        public Customer Customer { get; }
        public decimal CurrentAvailableAmount { get; private set; }

        // Indkomster
        public decimal Salary
        {
            get { return _financialInfo.Salary; }
            set
            {
                _financialInfo.Salary = value;
                OnPropertyChanged();
                UpdateTotals();
            }
        }

        public decimal RentalIncome
        {
            get { return _financialInfo.RentalIncome; }
            set
            {
                _financialInfo.RentalIncome = value;
                OnPropertyChanged();
                UpdateTotals();
            }
        }

        public decimal ChildBenefit
        {
            get { return _financialInfo.ChildBenefit; }
            set
            {
                _financialInfo.ChildBenefit = value;
                OnPropertyChanged();
                UpdateTotals();
            }
        }

        // Faste udgifter
        public decimal HousingExpense
        {
            get { return _financialInfo.HousingExpense; }
            set
            {
                _financialInfo.HousingExpense = value;
                OnPropertyChanged();
                UpdateTotals();
            }
        }

        public decimal LoanAndRepayment
        {
            get { return _financialInfo.LoanAndRepayment; }
            set
            {
                _financialInfo.LoanAndRepayment = value;
                OnPropertyChanged();
                UpdateTotals();
            }
        }

        public decimal InsuranceAndSubscriptions
        {
            get { return _financialInfo.InsuranceAndSubscriptions; }
            set
            {
                _financialInfo.InsuranceAndSubscriptions = value;
                OnPropertyChanged();
                UpdateTotals();
            }
        }

        // Summer
        public decimal TotalIncome { get { return _financialInfo.CalculateTotalIncome(); } }
        public decimal TotalExpenses { get { return _financialInfo.CalculateTotalExpenses(); }  }
        public decimal NewAvailableAmount { get { return _financialInfo.CalculateAvailableAmount(); }  }

        private bool _isReceiptVisible;
        public bool IsReceiptVisible
        {
            get { return _isReceiptVisible; }
            set
            {
                _isReceiptVisible = value;
                OnPropertyChanged();
            }
        }

        private string _errorMessage = string.Empty;
        public string ErrorMessage
        {
            get { return _errorMessage; }
            set 
            {
                _errorMessage = value;
                OnPropertyChanged();
            }
        }

        // ------ COMMANDS ------
        public ICommand UpdateAvailableAmountCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand BackCommand { get; }
        public ICommand CloseReceiptCommand { get; }
        public ICommand GoToAccountOverviewCommand { get; }

        // ------ EVENTS ------
        public event EventHandler? BackRequested;
        public event EventHandler<Customer>? AccountOverviewRequested;

        // ------- CONSTRUCTOR -------
        public EditFinancialInfoViewModel(Customer customer, ICustomerRepository customerRepository)
        {
            Customer = customer;
            _customerRepository = customerRepository;

            _financialInfo = _customerRepository.GetAvailableAmount(customer.CustomerId) ?? new AvailableAmount(0, customer.CustomerId, 0, 0, 0, 0, 0, 0, DateTime.Now);

            CurrentAvailableAmount = _financialInfo.CalculateAvailableAmount();

            UpdateAvailableAmountCommand = new RelayCommand(_ => ExecuteUpdateAvailableAmount());
            CancelCommand = new RelayCommand(_ => ExecuteCancel());
            BackCommand = new RelayCommand(_ => ExecuteBack());
            CloseReceiptCommand = new RelayCommand(_ => ExecuteCloseReceipt());
            GoToAccountOverviewCommand = new RelayCommand(_ => ExecuteGoToAccountOverview());
        }

        // ----- METODER -----
        private void UpdateTotals()
        {
            OnPropertyChanged(nameof(TotalIncome));
            OnPropertyChanged(nameof(TotalExpenses));
            OnPropertyChanged(nameof(NewAvailableAmount));
        }

        private void ExecuteUpdateAvailableAmount()
        {
            ErrorMessage = string.Empty;

            try
            {
                _customerRepository.UpdateAvailableAmount(_financialInfo);

                CurrentAvailableAmount = NewAvailableAmount;
                OnPropertyChanged(nameof(CurrentAvailableAmount));

                IsReceiptVisible = true;
            }
            catch(Exception)
            {
                ErrorMessage = "Oplysningerne kunne ikke gemmes.";
            }
        }

        private void ExecuteCancel()
        {
            BackRequested?.Invoke(this, EventArgs.Empty);
        }

        private void ExecuteCloseReceipt()
        {
            IsReceiptVisible = false;
        }

        private void ExecuteBack()
        {
            BackRequested?.Invoke(this, EventArgs.Empty);
        }

        private void ExecuteGoToAccountOverview()
        {
            AccountOverviewRequested?.Invoke(this, Customer);
        }

        // Knapperne tilføj indkomst og udgift er nice to have - kan tilføjes senere.
    }
}

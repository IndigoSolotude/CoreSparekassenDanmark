using Core.Commands;
using Core.Models;
using Core.Repositories;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
namespace Core.ViewModels
{
    public class FixedTransfersViewModel : ViewModelBase
    {
        // ------ FELTER ------
        private readonly Employee _employee;
        private readonly IAccountRepository _accountRepository;
        private readonly IFixedTransferRepository _fixedTransferRepository;
        private FixedTransfer? _editedTransfer;

        // ----- PROPERTIES -----
        public Customer Customer { get; }
        public Account Account { get; }

        public ObservableCollection<FixedTransfer> FixedTransferList { get; } 
        = new ObservableCollection<FixedTransfer>();
        public List<FixedTransferInterval> IntervalList { get; }
        = Enum.GetValues<FixedTransferInterval>().ToList();

        // Modtagerkonto kan kun ændres, når man opretter en ny
        public bool IsNewTransfer { get {  return _editedTransfer == null; }  }
        // Listen
        private FixedTransfer? _selectedFixedTransfer;
        public FixedTransfer? SelectedFixedTransfer
        {
            get { return _selectedFixedTransfer; }
            set
            {
                _selectedFixedTransfer = value;
                OnPropertyChanged();
            }
        }

        // Formularen
        private bool _isFormEnabled;
        public bool IsFormEnabled
        {
            get { return _isFormEnabled; }
            set
            {
                _isFormEnabled = value;
                OnPropertyChanged();
            }
        }

        private string _recipientName = string.Empty;
        public string RecipientName
        {
            get { return _recipientName; }
            set
            {
                _recipientName = value;
                OnPropertyChanged();
            }
        }

        private string _recipientAccount = string.Empty;
        public string RecipientAccount
        {
            get { return _recipientAccount; }
            set
            {
                _recipientAccount = value;
                OnPropertyChanged();
            }
        }

        private decimal _amount;
        public decimal Amount
        {
            get { return _amount; }
            set
            {
                _amount = value;
                OnPropertyChanged();
            }
        }

        private FixedTransferInterval _selectedInterval = FixedTransferInterval.Monthly;
        public FixedTransferInterval SelectedInterval
        {
            get { return _selectedInterval; }
            set
            {
                _selectedInterval = value;
                OnPropertyChanged();
            }
        }

        private DateTime _startDate = DateTime.Today;
        public DateTime StartDate
        {
            get { return _startDate; }
            set
            {
                _startDate = value;
                OnPropertyChanged();
            }
        }

        private DateTime _endDate = DateTime.Today.AddYears(1);
        public DateTime EndDate
        {
            get { return _endDate; }
            set
            {
                _endDate = value;
                OnPropertyChanged();
            }
        }

        private string _description = string.Empty;
        public string Description
        {
            get { return _description; }
            set
            {
                _description = value;
                OnPropertyChanged();
            }
        }

		private FixedTransferStatus _selectedStatus = FixedTransferStatus.Active;
		public FixedTransferStatus SelectedStatus
		{
            get { return _selectedStatus; }
            set
            {
                _selectedStatus = value;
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

        // Kvitteringen
        private string _receiptTitle = string.Empty;
        public string ReceiptTitle
        {
            get { return _receiptTitle; }
            set
            {
                _receiptTitle = value;
                OnPropertyChanged();
            }
        }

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

        // ----- COMMANDS -----
        public ICommand CreateNewCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand BackCommand { get; }
        public ICommand CloseReceiptCommand { get; }
        public ICommand GoToAccountOverviewCommand { get; }

        // ------ EVENTS ------
        public event EventHandler? BackRequested;
        public event EventHandler<Customer>? AccountOverviewRequested;

        // ------ CONSTRUCTOR ------
        public FixedTransfersViewModel(Customer customer, Employee employee, Account account, IAccountRepository accountRepository, IFixedTransferRepository fixedTransferRepository)
        {
            Customer = customer;
            _employee = employee;
            Account = account;
            _accountRepository = accountRepository;
            _fixedTransferRepository = fixedTransferRepository;

            CreateNewCommand = new RelayCommand(_ => ExecuteCreateNew());
            EditCommand = new RelayCommand(_ => ExecuteEdit(), _ => SelectedFixedTransfer != null);
            DeleteCommand = new RelayCommand(_ => ExecuteDelete(), _ => SelectedFixedTransfer != null);
            SaveCommand = new RelayCommand(_ => ExecuteSave(), _ => IsFormEnabled);
            CancelCommand = new RelayCommand(_ => ExecuteCancel(), _ => IsFormEnabled);
            BackCommand = new RelayCommand(_ => ExecuteBack());
            CloseReceiptCommand = new RelayCommand(_ => ExecuteCloseReceipt());
            GoToAccountOverviewCommand = new RelayCommand(_ => ExecuteGoToAccountOverview());

            LoadFixedTransfers();
        }

        // ------- METODER -------
        private void LoadFixedTransfers()
        {
            FixedTransferList.Clear();

            foreach (FixedTransfer fixedTransfer in _fixedTransferRepository.GetByAccountId(Account.AccountId))
            {
                FixedTransferList.Add(fixedTransfer);
            }
        }

        private void ResetForm()
        {
            _editedTransfer = null;
            OnPropertyChanged(nameof(IsNewTransfer));

            RecipientName = string.Empty;
            RecipientAccount = string.Empty;
            Amount = 0;
            SelectedInterval = FixedTransferInterval.Monthly;
            StartDate = DateTime.Today;
            EndDate = DateTime.Today.AddYears(1);
            Description = string.Empty;
			SelectedStatus = FixedTransferStatus.Active;
			ErrorMessage = string.Empty;
            IsFormEnabled = false;
        }

        private void ExecuteCreateNew()
        {
            ResetForm();
            IsFormEnabled = true;
        }

        private void ExecuteEdit()
        {
            if (SelectedFixedTransfer == null)
            {
                return;
            }

            ResetForm();
            _editedTransfer = SelectedFixedTransfer;
            OnPropertyChanged(nameof(IsNewTransfer));

            Account? creditAccount = _accountRepository.GetById(_editedTransfer.FixedTransferCreditAccountId);

            RecipientName = _editedTransfer.FixedTransferRecipientName;
            RecipientAccount = creditAccount?.AccountNumber ?? string.Empty;
            Amount = _editedTransfer.FixedTransferAmount;
            SelectedInterval = _editedTransfer.FixedTransferInterval;
            StartDate = _editedTransfer.FixedTransferStartDate;
            EndDate = _editedTransfer.FixedTransferEndDate;
            Description = _editedTransfer.FixedTransferDescription;
            SelectedStatus = _editedTransfer.FixedTransferStatus;
            IsFormEnabled = true;
        }

        private void ExecuteDelete()
        {
            if (SelectedFixedTransfer == null)
            {
                return;
            }

            ErrorMessage = string.Empty;
			FixedTransferStatus oldStatus = SelectedFixedTransfer.FixedTransferStatus;
			try
            {
				SelectedFixedTransfer.FixedTransferStatus = FixedTransferStatus.Cancelled; _fixedTransferRepository.Update(SelectedFixedTransfer);
                FinishWithReceipt("Overførslen er annulleret"); // Annuleret er bare noget jeg fandt på. Jeg tænker lige vi skal have revideret hvad vi kalder handlingen - Noa
            }
            catch (Exception)
            {
                if (SelectedFixedTransfer != null)
                {
                    SelectedFixedTransfer.FixedTransferStatus = oldStatus;
                }
                ErrorMessage = "Overførslen kunne ikke annulleres";
            }
		}

        private void ExecuteSave()
        {
            ErrorMessage = string.Empty;

            if (Amount <= 0)
            {
                ErrorMessage = "Beløbet skal være større end 0.";
                return;
            }

            if (EndDate < StartDate)
            {
                ErrorMessage = "Slutdatoen skal være efter startdatoen.";
                return;
            }
            try
            {
                if (_editedTransfer == null)
                {
                    CreateTransfer();
                }
                else
                {
                    UpdateTransfer(_editedTransfer);
                }
            }
            catch (SqlException ex)
            {
                ErrorMessage = ex.Message;
            }
            catch (Exception)
            {
                ErrorMessage = "Overførslen kunne ikke gemmes.";
            }
        }

        private void CreateTransfer()
        {
            Account? creditAccount = _accountRepository.GetByAccountNumber(RecipientAccount);

            if (creditAccount == null || creditAccount.AccountId == Account.AccountId)
            {
                ErrorMessage = "Modtagerkontoen er ikke gyldig.";
                return;
            }

            FixedTransfer fixedTransfer = new FixedTransfer(0, _employee.EmployeeId, Account.AccountId, creditAccount.AccountId, Amount, SelectedInterval, StartDate, EndDate, Description, SelectedStatus, RecipientName);

            _fixedTransferRepository.Add(fixedTransfer);
            FinishWithReceipt("Overførslen er oprettet");
        }

        private void UpdateTransfer(FixedTransfer fixedTransfer)
        {
            fixedTransfer.FixedTransferRecipientName = RecipientName;
            fixedTransfer.FixedTransferAmount = Amount;
            fixedTransfer.FixedTransferInterval = SelectedInterval;
            fixedTransfer.FixedTransferStartDate = StartDate;
            fixedTransfer.FixedTransferEndDate = EndDate;
            fixedTransfer.FixedTransferDescription = Description;
            fixedTransfer.FixedTransferStatus = SelectedStatus;

            _fixedTransferRepository.Update(fixedTransfer);
            FinishWithReceipt("Overførslen er redigeret");
        }

        private void FinishWithReceipt(string title)
        {
            LoadFixedTransfers();
            ResetForm();
            ReceiptTitle = title;
            IsReceiptVisible = true;
        }

        private void ExecuteCancel()
        {
            ResetForm();
        }

        private void ExecuteBack()
        {
            BackRequested?.Invoke(this, EventArgs.Empty);
        }

        private void ExecuteCloseReceipt()
        {
            IsReceiptVisible = false;
        }

        private void ExecuteGoToAccountOverview()
        {
            AccountOverviewRequested?.Invoke(this, Customer);
        }
    }
}

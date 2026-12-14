using Core.Commands;
using Core.Models;
using Core.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Input;

namespace Core.ViewModels
{
    public class CreateQuickTransferViewModel : ViewModelBase
    {
        // ----- FELTER -----
        private readonly IAccountRepository _accountRepository;
        private readonly ITransactionRepository _transactionRepository;
        private readonly Employee _employee;

        // ----- PROPERTIES -----
        public Customer Customer { get; }
        public List<Account> AccountList { get; }
        public Transaction? CreatedTransaction { get; private set; }

        private Account? _selectedDebitAccount;
        public Account? SelectedDebitAccount
        {
            get { return _selectedDebitAccount; }
            set 
            {
                _selectedDebitAccount = value;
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

        private decimal _transactionAmount;
        public decimal TransactionAmount
        {
            get { return _transactionAmount; }
            set
            {
                _transactionAmount = value;
                OnPropertyChanged();
            }
        }

        private DateTime _transferDate = DateTime.Today;
        public DateTime TransferDate
        {
            get { return _transferDate; }
            set
            {
                _transferDate = value;
                OnPropertyChanged();
            }
        }

        private string _transferNote = string.Empty;
        public string TransferNote
        {
            get { return _transferNote; }
            set
            {
                _transferNote = value;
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

        private bool _isReceiptVisible;
        public bool IsReceiptVisible
        {
            get { return  _isReceiptVisible; }
            set
            {
                _isReceiptVisible = value;
                OnPropertyChanged();
            }
        }

        // ----- COMMANDS -----
        public ICommand CreateTransferCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand BackCommand { get; }
        public ICommand CloseReceiptCommand { get; }
        public ICommand GoToAccountOverviewCommand { get; }

        // ----- EVENTS -----
        public event EventHandler? BackRequested;
        public event EventHandler<Customer>? AccountOverviewRequested;

        // ----- CONSTRUCTOR -----
        public CreateQuickTransferViewModel(Customer customer, Employee employee, Account debitAccount, IAccountRepository accountRepository, ITransactionRepository transactionRepository)
        {
            Customer = customer;
            _employee = employee;
            _accountRepository = accountRepository;
            _transactionRepository = transactionRepository;

            AccountList = _accountRepository.GetByCustomerId(customer.CustomerId);
            SelectedDebitAccount = AccountList.FirstOrDefault(account => account.AccountId == debitAccount.AccountId);

            CreateTransferCommand = new RelayCommand(_ => ExecuteCreateTransfer());
            BackCommand = new RelayCommand(_ => ExecuteBack());
            CancelCommand = new RelayCommand(_ => ExecuteCancel());
            CloseReceiptCommand = new RelayCommand(_ => ExecuteCloseReceipt());
            GoToAccountOverviewCommand = new RelayCommand(_ => ExecuteGoToAccountOverview());
        }

        // ------ METODER ------
        private void ExecuteCreateTransfer()
        {
            ErrorMessage = string.Empty;

            if (SelectedDebitAccount == null)
            {
                ErrorMessage = "Vælg en debiteringskonto.";
                return;
            }

            try
            {
                Account? creditAccount = _accountRepository.GetByAccountNumber(RecipientAccount);

                if (creditAccount == null)
                {
                    ErrorMessage = "Modtagerkontoen findes ikke.";
                    return;
                }

                if (TransferDate.Date < DateTime.Today)
                {
                    ErrorMessage = "Overførselsdatoen må ikke være i fortiden.";
                    return;
                }

                Transaction transaction = new Transaction(
                    0,
                    _employee.EmployeeId,
                    null,
                    SelectedDebitAccount.AccountId,
                    creditAccount.AccountId,
                    false,
                    TransactionType.StandardTransfer,
                    TransferDate,
                    TransactionAmount,
                    TransferNote);

                if (!transaction.ValidateTransaction(SelectedDebitAccount))
                {
                    ErrorMessage = "Tjek beløbet, og at der er nok penge på kontoen.";
                    return;
                }


                _transactionRepository.Add(transaction);
                CreatedTransaction = transaction;
                IsReceiptVisible = true;
            }
            catch (Exception)
            {
                ErrorMessage = "Overførsel kunne ikke laves";
            }
        
        }

        private void ExecuteCloseReceipt()
        {
            IsReceiptVisible = false;
            TransactionAmount = 0;
        }

        private void ExecuteCancel()
        {
            BackRequested?.Invoke(this, EventArgs.Empty);
        }

        private void ExecuteBack()
        {
            BackRequested?.Invoke(this, EventArgs.Empty);
        }

        private void ExecuteGoToAccountOverview()
        {
            AccountOverviewRequested?.Invoke(this, Customer);
        }
    }

}

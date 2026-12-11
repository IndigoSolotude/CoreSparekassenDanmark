using System;
using Core.Commands;
using Core.Models;
using Core.Repositories;
using System.Windows.Input;
using System.Collections.ObjectModel;

namespace Core.ViewModels
{
    public class AccountOverviewViewModel : ViewModelBase
    {
        // ------- FELTER -------
        private readonly IAccountRepository _accountRepository;
        private readonly ITransactionRepository _transactionRepository;

        // ------- PROPERTIES -------
        public Customer Customer { get; }

        public ObservableCollection<Account> AccountList { get; set; }
            = new ObservableCollection<Account>();
        public ObservableCollection<Transaction> TransactionList { get; set; }
            = new ObservableCollection<Transaction>();

        private Account? _selectedAccount;
        public Account? SelectedAccount
        {
            get {  return _selectedAccount; }
            set
            {
                _selectedAccount = value;
                OnPropertyChanged();
                LoadTransactions();
            }
        }

        // ------ COMMANDS ------
        public ICommand FixedTransfersCommand { get; }
        public ICommand CreateTransferCommand { get; }
        public ICommand BackCommand { get; }

        // ------ EVENTS ------
        public event EventHandler<Account>? FixedTransfersRequested;
        public event EventHandler<Account>? CreateTransferRequested;
        public event EventHandler? BackRequested;

        // ------ CONSTRUCTOR ------
        public AccountOverviewViewModel(Customer customer, IAccountRepository accountRepository, ITransactionRepository transactionRepository)
        {
            Customer = customer;
            _accountRepository = accountRepository;
            _transactionRepository = transactionRepository;

            FixedTransfersCommand = new RelayCommand (_ => ExecuteFixedTransfers(), _ => SelectedAccount != null);
            CreateTransferCommand = new RelayCommand (_ => ExecuteCreateTransfer(), _ => SelectedAccount != null);
            BackCommand = new RelayCommand(_ => ExecuteBack());

            LoadAccounts();
        }

        // ------ METODER ------
        private void LoadAccounts()
        {
            AccountList.Clear();

            foreach (Account account in _accountRepository.GetByCustomerId(Customer.CustomerId))
            {
                AccountList.Add(account);
            }
            if (AccountList.Count > 0)
            {
                SelectedAccount = AccountList[0];
            }
        }

        private void LoadTransactions()
        {
            TransactionList.Clear();

            if (SelectedAccount == null)
            {
                return;
            }
            foreach (Transaction transaction in _transactionRepository.GetByAccountId(SelectedAccount.AccountId))
            {
                TransactionList.Add(transaction);
            }
        }

        private void ExecuteFixedTransfers()
        {
            if (SelectedAccount != null)
            {
                FixedTransfersRequested?.Invoke(this, SelectedAccount);
            }
        }

        private void ExecuteCreateTransfer()
        {
            if (SelectedAccount != null)
            {
                CreateTransferRequested?.Invoke(this, SelectedAccount);
            }
        }

        private void ExecuteBack()
        {
            BackRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}

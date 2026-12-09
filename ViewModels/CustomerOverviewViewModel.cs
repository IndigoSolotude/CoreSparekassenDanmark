using Core.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using Core.Commands;
using Core.Repositories;
using System.Windows.Input;

namespace Core.ViewModels
{
    public class CustomerOverviewViewModel : ViewModelBase
    {
        // FELTER
        private readonly IAccountRepository _accountRepository;
        private readonly ICaseRepository _caseRepository;

        // PROPERTIES
        public Customer Customer{  get; }

        public ObservableCollection<Account> AccountList
        { get; set; } = new ObservableCollection<Account>();

        public ObservableCollection<Case> CaseList
        { get; set; } = new ObservableCollection<Case>();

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

        // CONSTRUCTOR
        public CustomerOverviewViewModel(Customer customer, IAccountRepository accountRepository, ICaseRepository caseRepository)
        {
            Customer = customer;
            _accountRepository = accountRepository;
            _caseRepository = caseRepository;

            OpenAccountsCommand = new RelayCommand(_ => ExecuteOpenAccounts());
        }

        // EVENTS
        public event EventHandler<Customer>? AccountsRequested;

        public ICommand OpenAccountsCommand { get; }

        private void ExecuteOpenAccounts()
        {
            AccountsRequested?.Invoke(this, Customer);
        }
    }  
        
    
}

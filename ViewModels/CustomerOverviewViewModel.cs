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
            OpenCaseCommand = new RelayCommand(parameter =>
            {
                if (parameter is Case customerCase)
                {
                    ExecuteOpenCase(customerCase);
                }
            });
            OpenCasesCommand = new RelayCommand(_ => ExecuteOpenCases());
            OpenAvailableAmountCommand = new RelayCommand(_ => ExecuteOpenAvailableAmount());
            
        }

        // EVENTS
        public event EventHandler<Customer>? AccountsRequested;
        public event EventHandler<Case>? CaseRequested;
        // public event EventHandler<FamilyGroup>? FamilyGroupsRequested; NICE TO HAVE HVIS VI NÅR DET
        public event EventHandler<Customer>? AvailableAmountRequested;
        public event EventHandler<Customer>? CasesRequested;

        public ICommand OpenAccountsCommand { get; }
        public ICommand OpenCaseCommand { get; }
        // public ICommand OpenFamilyGroupsCommand { get; } NICE TO HAVE HVIS VI NÅR DET
        public ICommand OpenAvailableAmountCommand { get; }
        public ICommand OpenCasesCommand { get; }

        private void ExecuteOpenAccounts()
        {
            AccountsRequested?.Invoke(this, Customer);
        }

        private void ExecuteOpenCase(Case customerCase)
        {
            CaseRequested?.Invoke(this, customerCase);
        }

        /* private void ExecuteOpenFamilyGroups() NICE TO HAVE HVIS VI NÅR DET
        {
            FamilyGroupsRequested?.Invoke(this, Customer);
        }*/

        private void ExecuteOpenAvailableAmount()
        {
            AvailableAmountRequested?.Invoke(this, Customer);
        }

        private void ExecuteOpenCases()
        {
            CasesRequested?.Invoke(this, Customer);
        }
    }  
        
    
}

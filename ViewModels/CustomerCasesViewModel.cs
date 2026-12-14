using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Core.Commands;
using Core.Models;
using Core.Repositories;

namespace Core.ViewModels
{
    public class CustomerCasesViewModel : ViewModelBase
    {
        // Repository-interface til at hente kundens sager.
        private readonly ICaseRepository _caseRepository;

        // Kunden, hvis sager bliver vist.
        public Customer Customer { get; }

        // Liste over kundens sager.
        public ObservableCollection<Case> CaseList { get; }

        // Beregner antallet af sager ud fra listen.
        public int CaseCount => CaseList.Count;

        // Commands, som View'et binder sine knapper til.
        public ICommand OpenCaseCommand { get; }
        public ICommand CreateCaseCommand { get; }
        public ICommand BackCommand { get; }

        // Events, som MainViewModel lytter på.
        public event EventHandler<Case>? CaseRequested;
        public event EventHandler<Customer>? CreateCaseRequested;
        public event EventHandler? BackRequested;

        // Constructor.
        public CustomerCasesViewModel(
            Customer customer,
            ICaseRepository caseRepository)
        {
            Customer = customer
                ?? throw new ArgumentNullException(nameof(customer));

            _caseRepository = caseRepository
                ?? throw new ArgumentNullException(nameof(caseRepository));

            // Henter alle sager tilhørende den valgte kunde.
            CaseList = new ObservableCollection<Case>(
                _caseRepository.GetByCustomerId(Customer.CustomerId));

            // Opdaterer antallet, hvis listen ændres.
            CaseList.CollectionChanged += (_, _) =>
                OnPropertyChanged(nameof(CaseCount));

            // Åbner den sag, som brugeren har valgt.
            OpenCaseCommand = new RelayCommand(parameter =>
            {
                if (parameter is Case customerCase
                    && CaseList.Contains(customerCase))
                {
                    ExecuteOpenCase(customerCase);
                }
            },
            parameter => parameter is Case customerCase
                && CaseList.Contains(customerCase));

            // Forbinder commands med deres Execute-metoder.
            CreateCaseCommand =
                new RelayCommand(_ => ExecuteCreateCase());

            BackCommand =
                new RelayCommand(_ => ExecuteBack());
        }

        // Sender den valgte sag videre til MainViewModel.
        private void ExecuteOpenCase(Case customerCase)
        {
            CaseRequested?.Invoke(this, customerCase);
        }

        // Sender kunden videre til MainViewModel,
        // så kunden er valgt på forhånd ved oprettelse.
        private void ExecuteCreateCase()
        {
            CreateCaseRequested?.Invoke(this, Customer);
        }

        // Fortæller MainViewModel, at brugeren vil tilbage.
        private void ExecuteBack()
        {
            BackRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}

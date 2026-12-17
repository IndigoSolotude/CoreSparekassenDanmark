using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;
using Core.Commands;
using Core.Models;
using Core.Repositories;
using System.Collections.ObjectModel;

namespace Core.ViewModels
{
    public class CustomerSearchViewModel : ViewModelBase
    {
        // Fields
        private readonly ICustomerRepository _customerRepository;

        // Constructor
        public CustomerSearchViewModel(ICustomerRepository customerRepository, string startText = "")
        {
            _customerRepository = customerRepository; // Gemmer repository til kunder
            SearchCustomerCommand = new RelayCommand(_ => ExecuteSearchCustomer()); // Søg-knappen
            SelectCustomerCommand = new RelayCommand(_ => ExecuteSelectCustomer(), _ => SelectedCustomer != null); // Vælg-knappen. Kan kun bruges, når en kunde er valgt
            BackCommand = new RelayCommand(_ => ExecuteBack()); // Tilbage-knappen

            if (startText != string.Empty) // Hvis vi kommer fra Dashboardet med en søgetekst
            {
                SearchText = startText; // Viser teksten i søgefeltet
                ExecuteSearchCustomer(); // Søger med det samme
            }
        }

        // Properties
        private string _searchText = string.Empty;
        public string SearchText // Teksten, brugeren søger efter
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<Customer> CustomerList { get; } = new ObservableCollection<Customer>(); // Kun "Get", da listen aldrig ændres, kun indholdet

        public int ResultCount => CustomerList.Count; // Antal fundet kunder

        private Customer? _selectedCustomer; // ? fordi der ikke er valgt en kunde på forhånd
        public Customer? SelectedCustomer // Kunden, brugeren har klikket på i listen
        {
            get => _selectedCustomer;
            set
            {
                _selectedCustomer = value;
                OnPropertyChanged();
            }
        }

		private string _errorMessage = string.Empty;
		public string ErrorMessage // Fejlbesked som Viewet viser (hvis nu at vores database ikke er "tilgængelig"
		{
			get => _errorMessage;
			set
			{
				_errorMessage = value;
				OnPropertyChanged();
			}
		}

		// Commands
		public ICommand SearchCustomerCommand { get; }
        public ICommand SelectCustomerCommand { get; }
        public ICommand BackCommand { get; }

        // Events
        public event EventHandler<Customer>? CustomerSelected; // Melder, at en kunde er valgt (kunden sendes med)
        public event EventHandler? BackRequested; // Melder, at brugeren vil tilbage

		// Methods
		private void ExecuteSearchCustomer() // Søger efter kunder og fylder listen med resultatet
		{
			ErrorMessage = string.Empty; // Fjerner en gammel fejlbesked
			CustomerList.Clear(); // Fjerner det gamle søgeresultat

			try
			{
				foreach (Customer customer in _customerRepository.Search(SearchText)) // Henter de kunder, der matcher søgeteksten
				{
					CustomerList.Add(customer); // Lægger kunden i listen
				}
			}
			catch (Exception) // Hvis vores database er nede
			{
				ErrorMessage = "Kundeoplysningerne er ikke tilgængelige lige nu. Prøv igen senere.";
			}

			OnPropertyChanged(nameof(ResultCount)); // Fortæller Viewet, at antallet af resultater er ændret
		}

		private void ExecuteSelectCustomer() // Melder den valgte kunde videre
		{
			if (SelectedCustomer != null) // Kun hvis en kunde er valgt
			{
				CustomerSelected?.Invoke(this, SelectedCustomer); // Sender kunden videre til dem, der lytter
			}
		}

		private void ExecuteBack() // Melder, at brugeren vil tilbage
		{
			BackRequested?.Invoke(this, EventArgs.Empty); // Sender beskeden til dem, der lytter
		}

	}

}

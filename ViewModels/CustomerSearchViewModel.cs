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
        public CustomerSearchViewModel(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
            SearchCustomerCommand = new RelayCommand(_ => ExecuteSearchCustomer());
            SelectCustomerCommand = new RelayCommand(_ => ExecuteSelectCustomer(), _ => SelectedCustomer != null);
            BackCommand = new RelayCommand(_ => ExecuteBack());
        }

        // Properties
        private string _searchText = string.Empty;
        public string SearchText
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
        public Customer? SelectedCustomer
        {
            get => _selectedCustomer;
            set
            {
                _selectedCustomer = value;
                OnPropertyChanged();
            }
        }

        // Commands
        public ICommand SearchCustomerCommand { get; }
        public ICommand SelectCustomerCommand { get; }
        public ICommand BackCommand { get; }

        // Events
        public event EventHandler<Customer>? CustomerSelected;
        public event EventHandler? BackRequested;

		// Methods
		private void ExecuteSearchCustomer()
		{
			CustomerList.Clear();

			foreach (Customer customer in _customerRepository.Search(SearchText))
			{
				CustomerList.Add(customer);
			}

			OnPropertyChanged(nameof(ResultCount));
		}

		private void ExecuteSelectCustomer()
		{
			if (SelectedCustomer != null)
			{
				CustomerSelected?.Invoke(this, SelectedCustomer);
			}
		}

		private void ExecuteBack()
		{
			BackRequested?.Invoke(this, EventArgs.Empty);
		}

	}

}

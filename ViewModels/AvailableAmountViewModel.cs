using System;
using System.Collections.Generic;
using System.Text;
using Core.Commands;
using Core.Models;
using Core.Repositories;
using System.Windows.Input;

namespace Core.ViewModels
{
    public class AvailableAmountViewModel : ViewModelBase
    {
        // --------- FELTER ----------
        private readonly ICustomerRepository _customerRepository;

        // --------- PROPERTIES ---------
        public Customer Customer { get; } 
        public AvailableAmount? FinancialInfo { get; }

        public decimal TotalIncome { get; }
        public decimal TotalExpenses { get; }
        public decimal AvailableAmount { get; }

        // ---------- COMMANDS --------
        public ICommand EditFinancialInfoCommand { get; }
        public ICommand BackCommand { get; }

        // --------- EVENTS --------
        public event EventHandler<Customer>? EditFinancialInfoRequested;
        public event EventHandler? BackRequested;

        // -------- CONSTRUCTOR -------
        public AvailableAmountViewModel(Customer customer, ICustomerRepository customerRepository)
        {
            Customer = customer;
            _customerRepository = customerRepository;

            FinancialInfo = _customerRepository.GetAvailableAmount(customer.CustomerId);

            if (FinancialInfo != null)
            {
                TotalIncome = FinancialInfo.CalculateTotalIncome();
                TotalExpenses = FinancialInfo.CalculateTotalExpenses();
                AvailableAmount = FinancialInfo.CalculateAvailableAmount();
            }

            EditFinancialInfoCommand = new RelayCommand(_ => ExecuteEditFinancialInfo());
            BackCommand = new RelayCommand(_ => ExecuteBack());
        }

        // ------- METODER -------
        private void ExecuteEditFinancialInfo()
        {
            EditFinancialInfoRequested?.Invoke(this, Customer);
        }

        private void ExecuteBack()
        {
            BackRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}

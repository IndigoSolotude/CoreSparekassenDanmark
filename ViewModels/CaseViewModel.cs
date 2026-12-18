using System;
using System.Windows.Input;
using Core.Commands;
using Core.Models;

namespace Core.ViewModels
{
	public class CaseViewModel : ViewModelBase
	{
		// Den sag og kunde der bliver vist
		public Case Case { get; }
		public Customer Customer { get; }

		// Medarbejderen der har sagen
		public Employee? CreatedBy { get; }


		// Teksten efter datoen 
		public string CreatedByText
		{
			get
			{
				if (CreatedBy == null)
				{
					return string.Empty;
				}

				return "  |  " + CreatedBy.FirstName + " " + CreatedBy.LastName;
			}
		}


		// Command og event til navigation
		public ICommand BackCommand { get; }
		public event EventHandler? BackRequested;

		public CaseViewModel(Case customerCase, Customer customer, Employee? createdBy)
		{
			Case = customerCase;
			Customer = customer;
			CreatedBy = createdBy;

			BackCommand = new RelayCommand(_ => ExecuteBack());
		}

		// MainViewModel håndterer navigationen tilbage
		private void ExecuteBack()
		{
			BackRequested?.Invoke(this, EventArgs.Empty);
		}
	}
}
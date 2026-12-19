using System;
using System.Collections.Generic;
using System.Windows.Input;
using Core.Commands;
using Core.Models;
using Core.Repositories;

namespace Core.ViewModels
{
	public class CaseViewModel : ViewModelBase
	{
		private readonly ICaseRepository _caseRepository; // Bruges til at gemme ændringer

		public Case Case { get; }
		public Customer Customer { get; }
		public Employee? CreatedBy { get; } // Medarbejderen, der har sagen
		public bool CanEdit { get; } // Praktikanter må ikke redigere

		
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

		// Valgmuligheder i redigeringsformularen
		public List<string> StatusList { get; } = new List<string> { "New", "Pending", "Completed" };
		public List<string> DepartmentList { get; } = new List<string> { "Ingen afdeling" };

		// Formularens felter starter med sagens nuværende værdier
		private bool _isEditing;
		public bool IsEditing { get => _isEditing; set { _isEditing = value; OnPropertyChanged(); } }

		private string _editStatus = string.Empty;
		public string EditStatus { get => _editStatus; set { _editStatus = value; OnPropertyChanged(); } }

		private string _editDepartment = string.Empty;
		public string EditDepartment { get => _editDepartment; set { _editDepartment = value; OnPropertyChanged(); } }

		private DateTime? _editDueDate;
		public DateTime? EditDueDate { get => _editDueDate; set { _editDueDate = value; OnPropertyChanged(); } }

		private string _editNotes = string.Empty;
		public string EditNotes { get => _editNotes; set { _editNotes = value; OnPropertyChanged(); } }

		private string _errorMessage = string.Empty;
		public string ErrorMessage { get => _errorMessage; set { _errorMessage = value; OnPropertyChanged(); } }

		public ICommand EditCommand { get; }
		public ICommand SaveCommand { get; }
		public ICommand CancelEditCommand { get; }
		public ICommand BackCommand { get; }
		public event EventHandler? BackRequested;

		public CaseViewModel(Case customerCase, Customer customer, Employee? createdBy, ICaseRepository caseRepository, bool isTrainee)
		{
			Case = customerCase;
			Customer = customer;
			CreatedBy = createdBy;
			_caseRepository = caseRepository;
			CanEdit = !isTrainee;

			foreach (string name in Enum.GetNames(typeof(AssignedDepartment)))
			{
				DepartmentList.Add(name);
			}

			EditCommand = new RelayCommand(_ => ExecuteEdit());
			SaveCommand = new RelayCommand(_ => ExecuteSave());
			CancelEditCommand = new RelayCommand(_ => IsEditing = false);
			BackCommand = new RelayCommand(_ => BackRequested?.Invoke(this, EventArgs.Empty));
		}

		// Åbner formularen med sagens nuværende værdier
		private void ExecuteEdit()
		{
			ErrorMessage = string.Empty;
			EditStatus = Case.Status;
			EditNotes = Case.Notes;
			EditDueDate = Case.DueDate;
			EditDepartment = Case.AssignedDepartment?.ToString() ?? "Ingen afdeling";
			IsEditing = true;
		}

		// Gemmer ændringerne
		private void ExecuteSave()
		{
			ErrorMessage = string.Empty;
			string oldStatus = Case.Status;
			AssignedDepartment? oldDepartment = Case.AssignedDepartment;
			DateTime? oldDueDate = Case.DueDate;
			string oldNotes = Case.Notes;

			Case.Status = EditStatus;
			Case.DueDate = EditDueDate;
			Case.Notes = EditNotes;

			if (EditDepartment == "Ingen afdeling")
			{
				Case.AssignedDepartment = null;
			}
			else
			{
				Case.AssignedDepartment = Enum.Parse<AssignedDepartment>(EditDepartment);
			}

			try
			{
				_caseRepository.Update(Case);
				IsEditing = false;
			}
			catch (Exception)
			{
				Case.Status = oldStatus;
				Case.AssignedDepartment = oldDepartment;
				Case.DueDate = oldDueDate;
				Case.Notes = oldNotes;
				ErrorMessage = "Sagen kunne ikke gemmes. Prøv igen senere.";
			}

			OnPropertyChanged(nameof(Case)); 
		}
	}
}
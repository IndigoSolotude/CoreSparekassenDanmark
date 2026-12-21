using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows.Input;
using Core.Commands;
using Core.Models;
using Core.Repositories;

namespace Core.ViewModels
{
	public class DocumentViewModel : ViewModelBase
	{
		// Fields
		private readonly IInformationLibraryRepository _informationLibraryRepository; // Repository til biblioteket. Bruges til at gemme ændret status

		// Constructor
		public DocumentViewModel(Document document, IInformationLibraryRepository informationLibraryRepository)
		{
			Document = document; // Gemmer det dokument, der skal vises
			_informationLibraryRepository = informationLibraryRepository; // Gemmer repository til biblioteket
			ShowFileCommand = new RelayCommand(_ => ExecuteShowFile()); // "Vis"-knappen ved den vedhæftede fil
			ToggleStatusCommand = new RelayCommand(_ => ExecuteToggleStatus()); // Skifter mellem Gældende og Ophævet
			BackCommand = new RelayCommand(_ => ExecuteBack()); // Tilbage-knappen
		}

		// Properties
		public Document Document { get; } // Dokumentet, der vises. Kun "Get", da vi altid viser det samme dokument

		public string FileName => Path.GetFileName(Document.FilePath); // Kun filens navn, fx "KYC-procedure.pdf"

		public string StatusText // Status på dansk, som Viewet viser
		{
			get
			{
				if (Document.DocumentStatus == DocumentStatus.Active)
				{
					return "Gældende";
				}

				return "Ophævet";
			}
		}

		public string ToggleStatusText // Teksten på knappen, som skifter med dokumentets status
		{
			get
			{
				if (Document.DocumentStatus == DocumentStatus.Active)
				{
					return "Markér som ophævet";
				}

				return "Markér som gældende";
			}
		}

		private string _errorMessage = string.Empty;
		public string ErrorMessage // Fejlbesked til brugeren, hvis ændringen ikke kunne gemmes
		{
			get => _errorMessage;
			set { _errorMessage = value; OnPropertyChanged(); }
		}

		// Commands
		public ICommand ShowFileCommand { get; }
		public ICommand ToggleStatusCommand { get; }
		public ICommand BackCommand { get; }

		// Events
		public event EventHandler? BackRequested; // Melder, at brugeren vil tilbage

		// Methods
		private void ExecuteShowFile() // Åbner filen i det program, Windows bruger til den filtype ------ Det kan evt. vøre, at dette skal slettes, da jeg ikke helt ved om vi kan jeg kommer til at knække koden angående PDF visning. 
		{
			if (!File.Exists(Document.FilePath)) // Hvis filen ikke findes, sker der ingenting
			{
				return;
			}

			Process.Start(new ProcessStartInfo(Document.FilePath) { UseShellExecute = true }); 
		}

		private void ExecuteToggleStatus() // Skifter dokumentets status og gemmer den i databasen
		{
			ErrorMessage = string.Empty;
			DocumentStatus oldStatus = Document.DocumentStatus; // Gemmer den gamle status, så vi kan gå tilbage hvis det fejler

			if (oldStatus == DocumentStatus.Active)
			{
				Document.DocumentStatus = DocumentStatus.Repealed;
			}
			else
			{
				Document.DocumentStatus = DocumentStatus.Active;
			}

			try
			{
				_informationLibraryRepository.UpdateDocument(Document);
			}
			catch (Exception)
			{
				Document.DocumentStatus = oldStatus; 
				ErrorMessage = "Dokumentet kunne ikke opdateres. Prøv igen senere.";
			}

			OnPropertyChanged(nameof(StatusText)); // Fortæller Viewet at teksterne skal opdateres
			OnPropertyChanged(nameof(ToggleStatusText));
		}

		private void ExecuteBack() // Klokke: Vil gerne tilbage
		{
			BackRequested?.Invoke(this, EventArgs.Empty);
		}
	}
}
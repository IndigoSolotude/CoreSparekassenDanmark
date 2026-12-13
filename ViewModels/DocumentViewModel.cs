using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows.Input;
using Core.Commands;
using Core.Models;

namespace Core.ViewModels
{
	public class DocumentViewModel : ViewModelBase
	{
		// Constructor
		public DocumentViewModel(Document document)
		{
			Document = document; // Gemmer det dokument, der skal vises
			ShowFileCommand = new RelayCommand(_ => ExecuteShowFile()); // "Vis"-knappen ved den vedhæftede fil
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

		// Commands
		public ICommand ShowFileCommand { get; }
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

			Process.Start(new ProcessStartInfo(Document.FilePath) { UseShellExecute = true }); // UseShellExecute lader Windows vælge programmet, fx en PDF-læser --- Samme som ovenstående PDF visning
		}

		private void ExecuteBack() // Melder, at brugeren vil tilbage (Klokken)
		{
			BackRequested?.Invoke(this, EventArgs.Empty);
		}
	}
}
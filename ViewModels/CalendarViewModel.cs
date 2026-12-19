using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Input;
using Core.Commands;
using Core.Models;
using Core.Repositories;

namespace Core.ViewModels
{
	public class CalendarViewModel : ViewModelBase
	{
		// Fields
		private readonly Employee _currentEmployee;
		private readonly IMeetingRepository _meetingRepository;
		private DateTime _displayedMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1); // Første dag i måneden

		// Constructor
		public CalendarViewModel(Employee currentEmployee, IMeetingRepository meetingRepository)
		{
			_currentEmployee = currentEmployee;
			_meetingRepository = meetingRepository;
			PreviousMonthCommand = new RelayCommand(_ => ChangeMonth(-1)); // Forrige måned
			NextMonthCommand = new RelayCommand(_ => ChangeMonth(1)); // Næste måned
			OpenCreateCommand = new RelayCommand(_ => ExecuteOpenCreate()); // Åbner "Opret møde"
			CreateMeetingCommand = new RelayCommand(_ => ExecuteCreateMeeting(), _ => !string.IsNullOrWhiteSpace(Title)); // Kræver en titel
			CancelCreateCommand = new RelayCommand(_ => ExecuteCancelCreate()); // Lukker uden at gemme
			DeleteMeetingCommand = new RelayCommand(_ => ExecuteDeleteMeeting(), _ => SelectedMeeting != null); // Slet møde -- Kun når et møde er valgt
			LoadMeetings(); // Viser den nuværende måned fra start
		}

		// Properties
		public ObservableCollection<Meeting> MeetingList { get; } = new ObservableCollection<Meeting>(); // Møderne i måneden

		public string MonthTitle // Overskrift
		{
			get
			{
				string title = _displayedMonth.ToString("MMMM yyyy", new CultureInfo("da-DK"));
				return char.ToUpper(title[0]) + title.Substring(1);
			}
		}

		private Meeting? _selectedMeeting;
		public Meeting? SelectedMeeting // Det møde brugeren har klikket på
		{
			get => _selectedMeeting;
			set
			{
				_selectedMeeting = value;
				OnPropertyChanged();
			}
		}

		private string _errorMessage = string.Empty;
		public string ErrorMessage
		{
			get => _errorMessage;
			set
			{
				_errorMessage = value;
				OnPropertyChanged();
			}
		}

		// Navigeringsknapper (Commands)
		public ICommand PreviousMonthCommand { get; }
		public ICommand NextMonthCommand { get; }
		public ICommand DeleteMeetingCommand { get; } 

		// Methods
		private void ChangeMonth(int months) // Skifter måned og henter den nye måneds møder
		{
			_displayedMonth = _displayedMonth.AddMonths(months);
			SelectedMeeting = null;
			OnPropertyChanged(nameof(MonthTitle));
			LoadMeetings();
		}

		private void LoadMeetings() // Henter møderne for måenden
		{
			ErrorMessage = string.Empty;
			MeetingList.Clear();

			try
			{
				foreach (Meeting meeting in _meetingRepository.GetByMonth(_currentEmployee.EmployeeId, _displayedMonth.Year, _displayedMonth.Month))
				{
					MeetingList.Add(meeting);
				}
			}
			catch (Exception)
			{
				ErrorMessage = "Møderne kunne ikke hentes. Prøv igen senere.";
			}
		}

		private void ExecuteOpenCreate() // Åbner formularen med tomme felter
		{
			Title = string.Empty;
			MeetingDate = DateTime.Today;
			StartText = "09:00";
			EndText = "10:00";
			Description = string.Empty;
			SelectedPlatform = PlatformList[0];
			ErrorMessage = string.Empty;
			IsCreateVisible = true;
		}

		private void ExecuteCancelCreate() // Lukker formularen uden at gemme
		{
			ErrorMessage = string.Empty;
			IsCreateVisible = false;
		}

		private void ExecuteDeleteMeeting() // Sletter det valgte møde og henter månedens møder igen
		{
			if (SelectedMeeting == null)
			{
				return;
			}

			ErrorMessage = string.Empty;

			try
			{
				_meetingRepository.Delete(SelectedMeeting.MeetingId);
				SelectedMeeting = null;
				LoadMeetings(); // Henter listen igen, så mødet er væk
			}
			catch (Exception)
			{
				ErrorMessage = "Mødet kunne ikke slettes. Prøv igen senere.";
			}
		}

		private void ExecuteCreateMeeting() // Gemmer mødet
		{
			ErrorMessage = string.Empty;

			if (!TimeSpan.TryParse(StartText, out TimeSpan start) || !TimeSpan.TryParse(EndText, out TimeSpan end) || start.TotalHours >= 24 || end.TotalHours >= 24)
			{
				ErrorMessage = "Skriv tidspunkterne som tt:mm, fx 09:00.";
				return;
			}

			if (end <= start)
			{
				ErrorMessage = "Mødet skal slutte efter, at det starter.";
				return;
			}

			Meeting meeting = new Meeting(0, Title, MeetingDate.Date, start, end, Description, _currentEmployee.FirstName + " " + _currentEmployee.LastName, SelectedPlatform);

			try
			{
				_meetingRepository.Add(meeting, _currentEmployee.EmployeeId);
				IsCreateVisible = false;
				LoadMeetings(); // Viser det nye møde i listen
			}
			catch (Exception)
			{
				ErrorMessage = "Mødet kunne ikke oprettes. Prøv igen senere.";
			}
		}

		public ICommand OpenCreateCommand { get; }
		public ICommand CreateMeetingCommand { get; }
		public ICommand CancelCreateCommand { get; }

		// "Opret møde"
		private bool _isCreateVisible;
		public bool IsCreateVisible // Styrer, om formularen vises
		{
			get => _isCreateVisible;
			set
			{
				_isCreateVisible = value;
				OnPropertyChanged();
			}
		}

		private string _title = string.Empty;
		public string Title
		{
			get => _title;
			set
			{
				_title = value;
				OnPropertyChanged();
			}
		}

		private DateTime _meetingDate = DateTime.Today;
		public DateTime MeetingDate
		{
			get => _meetingDate;
			set
			{
				_meetingDate = value;
				OnPropertyChanged();
			}
		}

		private string _startText = "09:00";
		public string StartText // Starttidspunkt skrevet som 
		{
			get => _startText;
			set
			{
				_startText = value;
				OnPropertyChanged();
			}
		}

		private string _endText = "10:00";
		public string EndText // Sluttidspunkt skrevet som 
		{
			get => _endText;
			set
			{
				_endText = value;
				OnPropertyChanged();
			}
		}

		private string _description = string.Empty;
		public string Description
		{
			get => _description;
			set
			{
				_description = value;
				OnPropertyChanged();
			}
		}

		public List<string> PlatformList { get; } = new List<string> { "Microsoft Teams", "Zoom", "Fysisk møde" };

		private string _selectedPlatform = "Microsoft Teams";
		public string SelectedPlatform
		{
			get => _selectedPlatform;
			set
			{
				_selectedPlatform = value;
				OnPropertyChanged();
			}
		}
	}
}
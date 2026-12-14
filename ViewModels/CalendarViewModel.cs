using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Core.Commands;
using Core.Models;
using Core.Repositories;
using System.Globalization;
using System.Linq;

namespace Core.ViewModels
{
	public class CalendarViewModel : ViewModelBase
	{
		// Fields
		private readonly IMeetingRepository _meetingRepository;
		private readonly ICustomerRepository _customerRepository;

		// Constructor
		public CalendarViewModel(Employee currentEmployee, IMeetingRepository meetingRepository, ICustomerRepository customerRepository)
		{
			CurrentEmployee = currentEmployee; // Gemmer medarbejderen og repositories
			_meetingRepository = meetingRepository;
			_customerRepository = customerRepository;
			PreviousMonthCommand = new RelayCommand(_ => ExecutePreviousMonth()); // Viser forrige måned
			NextMonthCommand = new RelayCommand(_ => ExecuteNextMonth()); // Viser næste måned
			TodayCommand = new RelayCommand(_ => ExecuteToday()); // Springer til den nuværende måned
			OpenMeetingCommand = new RelayCommand(parameter => // Åbner det valgte møde
			{
				if (parameter is Meeting meeting)
				{
					ExecuteOpenMeeting(meeting);
				}
			});
			CloseMeetingDetailsCommand = new RelayCommand(_ => ExecuteCloseMeetingDetails()); // Lukker møde-detaljerne
			OpenCreateMeetingCommand = new RelayCommand(_ => ExecuteOpenCreateMeeting()); // Åbner "Opret møde"-dialogen
			SearchParticipantCommand = new RelayCommand(_ => ExecuteSearchParticipant()); // Søger efter kunder til deltagerlisten
			AddParticipantCommand = new RelayCommand(parameter => // Tilføjer en kunde som deltager
			{
				if (parameter is Customer customer)
				{
					ExecuteAddParticipant(customer);
				}
			});
			RemoveParticipantCommand = new RelayCommand(parameter => // Fjerner en kunde fra deltagerne
			{
				if (parameter is Customer customer)
				{
					ExecuteRemoveParticipant(customer);
				}
			});
			CreateMeetingCommand = new RelayCommand(_ => ExecuteCreateMeeting(), // Gemmer mødet. Kræver en titel
				_ => !string.IsNullOrWhiteSpace(Title));
			CancelCreateCommand = new RelayCommand(_ => ExecuteCancelCreate()); // Lukker "Opret møde" uden at gemme

			LoadMeetings(); // Viser den nuværende måned fra start
		}

		public Employee CurrentEmployee { get; }

		private DateTime _displayedMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
		public DateTime DisplayedMonth // Første dag i den viste måned
		{
			get => _displayedMonth;
			set
			{
				_displayedMonth = value;
				OnPropertyChanged();
				OnPropertyChanged(nameof(MonthTitle));
			}
		}

		public string MonthTitle // Overskrift til kalenderen, fx "December 2026"
		{
			get
			{
				string title = DisplayedMonth.ToString("MMMM yyyy", new CultureInfo("da-DK"));
				return char.ToUpper(title[0]) + title.Substring(1);
			}
		}


		// Properties
		public ObservableCollection<Meeting> MeetingList { get; } = new ObservableCollection<Meeting>(); // Alle møder i den viste måned

		public ObservableCollection<CalendarDay> CalendarDays { get; } = new ObservableCollection<CalendarDay>(); // Dagene i gitteret, også de grå dage fra forrige og næste måned

		private Meeting? _selectedMeeting;
		public Meeting? SelectedMeeting
		{
			get => _selectedMeeting;
			set
			{
				_selectedMeeting = value;
				OnPropertyChanged();
			}
		}

		private bool _isMeetingDetailsVisible;
		public bool IsMeetingDetailsVisible // Styrer, om møde-detaljerne vises
		{
			get => _isMeetingDetailsVisible;
			set
			{
				_isMeetingDetailsVisible = value;
				OnPropertyChanged();
			}
		}

		private bool _isCreateMeetingVisible;
		public bool IsCreateMeetingVisible // Styrer, om "Opret møde"-dialogen vises
		{
			get => _isCreateMeetingVisible;
			set
			{
				_isCreateMeetingVisible = value;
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

		private DateTime _startTime = DateTime.Today;
		public DateTime StartTime
		{
			get => _startTime;
			set
			{
				_startTime = value;
				OnPropertyChanged();
			}
		}

		private DateTime _endTime = DateTime.Today;
		public DateTime EndTime
		{
			get => _endTime;
			set
			{
				_endTime = value;
				OnPropertyChanged();
			}
		}

		public List<string> PlatformList { get; } = new List<string> { "Microsoft Teams", "Zoom", "Fysisk møde" }; // Valgmuligheder i platform-dropdownen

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

		private string _participantSearchText = string.Empty;
		public string ParticipantSearchText
		{
			get => _participantSearchText;
			set
			{
				_participantSearchText = value;
				OnPropertyChanged();
			}
		}

		public ObservableCollection<Customer> ParticipantSearchResults { get; } = new ObservableCollection<Customer>(); // Kunder fundet ved søgning

		public ObservableCollection<Customer> SelectedParticipants { get; } = new ObservableCollection<Customer>(); // Kunder valgt som deltagere på det nye møde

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

		// Commands
		public ICommand PreviousMonthCommand { get; }
		public ICommand NextMonthCommand { get; }
		public ICommand TodayCommand { get; }
		public ICommand OpenMeetingCommand { get; }
		public ICommand CloseMeetingDetailsCommand { get; }
		public ICommand OpenCreateMeetingCommand { get; }
		public ICommand SearchParticipantCommand { get; }
		public ICommand AddParticipantCommand { get; }
		public ICommand RemoveParticipantCommand { get; }
		public ICommand CreateMeetingCommand { get; }
		public ICommand CancelCreateCommand { get; }

		// Methods
		private void LoadMeetings() // Henter månedens møder og bygger kalendergitteret bagefter
		{
			MeetingList.Clear(); // Fjerner de gamle møder

			foreach (Meeting meeting in _meetingRepository.GetByMonth( // Henter medarbejderens møder for den viste måned
				CurrentEmployee.EmployeeId, DisplayedMonth.Year, DisplayedMonth.Month))
			{
				MeetingList.Add(meeting); // Lægger mødet i listen
			}

			BuildCalendarDays(); // Bygger gitteret ud fra de hentede møder
		}

		private void BuildCalendarDays() // Laver ét CalendarDay pr. dag i gitteret, startende på mandagen i ugen med den 1 --- Snak lige med  Thomas angående denne
		{
			CalendarDays.Clear(); // Tømmer gitteret, så vi starter forfra

			int daysFromMonday = ((int)DisplayedMonth.DayOfWeek + 6) % 7; // Hvor mange dage den 1. ligger efter mandag (mandag = 0, søndag = 6)
			DateTime firstShownDay = DisplayedMonth.AddDays(-daysFromMonday); // Gitterets første dag: mandagen i ugen med den 1.

			int daysInMonth = DateTime.DaysInMonth(DisplayedMonth.Year, DisplayedMonth.Month); // Antal dage i måneden (28-31)
			int weeks = (int)Math.Ceiling((daysFromMonday + daysInMonth) / 7.0); // Antal uger, rundet op, så gitteret slutter på en søndag

			for (int i = 0; i < weeks * 7; i++) // Én runde pr. dag i gitteret (uger × 7)
			{
				DateTime date = firstShownDay.AddDays(i); // Dagen i den aktuelle celle

				List<Meeting> meetingsThatDay = MeetingList // Finder dagens møder
					.Where(meeting => meeting.Date.Date == date.Date) // Beholder kun møder på netop denne dato
					.OrderBy(meeting => meeting.StartTime) // Sorterer efter starttid
					.ToList(); // Gør resultatet til en liste

				CalendarDays.Add(new CalendarDay( // Laver cellen og lægger den i gitteret
					date, // Datoen
					date.Month == DisplayedMonth.Month, // Hører dagen til den viste måned? (false = grå dag)
					date.Date == DateTime.Today, // Er det i dag?
					ISOWeek.GetWeekOfYear(date), // Ugenummer (som i Danmark)
					meetingsThatDay)); // Dagens møder
			}
		}

		private void ExecutePreviousMonth() // Flytter en måned tilbage og henter møderne igen
		{
			DisplayedMonth = DisplayedMonth.AddMonths(-1);
			LoadMeetings();
		}

		private void ExecuteNextMonth() // Flytter en måned frem og henter møderne igen
		{
			DisplayedMonth = DisplayedMonth.AddMonths(1);
			LoadMeetings();
		}

		private void ExecuteToday() // Hopper tilbage til den nuværende måned
		{
			DisplayedMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
			LoadMeetings();
		}

		private void ExecuteOpenMeeting(Meeting meeting) // Viser detaljerne for det valgte møde
		{
			SelectedMeeting = meeting;
			IsMeetingDetailsVisible = true;
		}

		private void ExecuteCloseMeetingDetails() // Lukker møde-detaljerne
		{
			IsMeetingDetailsVisible = false;
			SelectedMeeting = null;
		}

		private void ExecuteOpenCreateMeeting() // Åbner "Opret møde" med en tom formular
		{
			Title = string.Empty;
			MeetingDate = DateTime.Today;
			StartTime = DateTime.Today;
			EndTime = DateTime.Today;
			SelectedPlatform = PlatformList[0];
			ParticipantSearchText = string.Empty;
			ParticipantSearchResults.Clear();
			SelectedParticipants.Clear();
			Description = string.Empty;

			IsCreateMeetingVisible = true;
		}

		private void ExecuteSearchParticipant() // Søger efter kunder, der kan tilføjes som deltagere
		{
			ParticipantSearchResults.Clear();

			foreach (Customer customer in _customerRepository.Search(ParticipantSearchText))
			{
				ParticipantSearchResults.Add(customer);
			}
		}

		private void ExecuteAddParticipant(Customer customer) // Tilføjer en kunde som deltager, hvis kunden ikke allerede er valgt
		{
			foreach (Customer participant in SelectedParticipants)
			{
				if (participant.CustomerId == customer.CustomerId)
				{
					return;
				}
			}

			SelectedParticipants.Add(customer);
		}

		private void ExecuteRemoveParticipant(Customer customer) // Fjerner en kunde fra deltagerlisten
		{
			SelectedParticipants.Remove(customer);
		}

		private void ExecuteCreateMeeting() // Gemmer mødet. Deltagerne bliver til tekst, og første deltager bliver mødets kunde
		{
			List<string> names = new List<string>();

			foreach (Customer participant in SelectedParticipants)
			{
				names.Add(participant.FirstName + " " + participant.LastName);
			}

			names.Add(CurrentEmployee.FirstName + " " + CurrentEmployee.LastName);

			string participantsText = string.Join(", ", names);
			int? customerId = SelectedParticipants.Count > 0 ? SelectedParticipants[0].CustomerId : null;

			Meeting meeting = new Meeting(0, CurrentEmployee.EmployeeId, customerId, Title, MeetingDate, StartTime, EndTime, Description, participantsText, SelectedPlatform);

			_meetingRepository.Add(meeting);

			IsCreateMeetingVisible = false;
			LoadMeetings();
		}

		private void ExecuteCancelCreate() // Lukker "Opret møde" uden at gemme
		{
			IsCreateMeetingVisible = false;
		}
	}
}
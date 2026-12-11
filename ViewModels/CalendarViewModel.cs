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
		public CalendarViewModel(Employee currentEmployee, IMeetingRepository meetingRepository,
			ICustomerRepository customerRepository)
		{
			CurrentEmployee = currentEmployee;
			_meetingRepository = meetingRepository;
			_customerRepository = customerRepository;
			PreviousMonthCommand = new RelayCommand(_ => ExecutePreviousMonth());
			NextMonthCommand = new RelayCommand(_ => ExecuteNextMonth());
			TodayCommand = new RelayCommand(_ => ExecuteToday());
			OpenMeetingCommand = new RelayCommand(parameter =>
			{
				if (parameter is Meeting meeting)
				{
					ExecuteOpenMeeting(meeting);
				}
			});
			CloseMeetingDetailsCommand = new RelayCommand(_ => ExecuteCloseMeetingDetails());
			OpenCreateMeetingCommand = new RelayCommand(_ => ExecuteOpenCreateMeeting());
			SearchParticipantCommand = new RelayCommand(_ => ExecuteSearchParticipant());
			AddParticipantCommand = new RelayCommand(parameter =>
			{
				if (parameter is Customer customer)
				{
					ExecuteAddParticipant(customer);
				}
			});
			RemoveParticipantCommand = new RelayCommand(parameter =>
			{
				if (parameter is Customer customer)
				{
					ExecuteRemoveParticipant(customer);
				}
			});
			CreateMeetingCommand = new RelayCommand(_ => ExecuteCreateMeeting(),
				_ => !string.IsNullOrWhiteSpace(Title) && SelectedParticipants.Count > 0);
			CancelCreateCommand = new RelayCommand(_ => ExecuteCancelCreate());

			LoadMeetings();
		}

		public Employee CurrentEmployee { get; }

		private DateTime _displayedMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
		public DateTime DisplayedMonth
		{
			get => _displayedMonth;
			set
			{
				_displayedMonth = value;
				OnPropertyChanged();
				OnPropertyChanged(nameof(MonthTitle));
			}
		}

		public string MonthTitle
		{
			get
			{
				string title = DisplayedMonth.ToString("MMMM yyyy", new CultureInfo("da-DK"));
				return char.ToUpper(title[0]) + title.Substring(1);
			}
		}


		// Properties
		public ObservableCollection<Meeting> MeetingList { get; } = new ObservableCollection<Meeting>();

		public ObservableCollection<CalendarDay> CalendarDays { get; } = new ObservableCollection<CalendarDay>();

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
		public bool IsMeetingDetailsVisible
		{
			get => _isMeetingDetailsVisible;
			set
			{
				_isMeetingDetailsVisible = value;
				OnPropertyChanged();
			}
		}

		private bool _isCreateMeetingVisible;
		public bool IsCreateMeetingVisible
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

		public ObservableCollection<Customer> ParticipantSearchResults { get; } = new ObservableCollection<Customer>();

		public ObservableCollection<Customer> SelectedParticipants { get; } = new ObservableCollection<Customer>();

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
		private void LoadMeetings()
		{
			MeetingList.Clear();

			foreach (Meeting meeting in _meetingRepository.GetByMonth(
				CurrentEmployee.EmployeeId, DisplayedMonth.Year, DisplayedMonth.Month))
			{
				MeetingList.Add(meeting);
			}

			BuildCalendarDays();
		}

		private void BuildCalendarDays()
		{
			CalendarDays.Clear();

			int daysFromMonday = ((int)DisplayedMonth.DayOfWeek + 6) % 7;
			DateTime firstShownDay = DisplayedMonth.AddDays(-daysFromMonday);

			int daysInMonth = DateTime.DaysInMonth(DisplayedMonth.Year, DisplayedMonth.Month);
			int weeks = (int)Math.Ceiling((daysFromMonday + daysInMonth) / 7.0);

			for (int i = 0; i < weeks * 7; i++)
			{
				DateTime date = firstShownDay.AddDays(i);

				List<Meeting> meetingsThatDay = MeetingList
					.Where(meeting => meeting.Date.Date == date.Date)
					.OrderBy(meeting => meeting.StartTime)
					.ToList();

				CalendarDays.Add(new CalendarDay(
					date,
					date.Month == DisplayedMonth.Month,
					date.Date == DateTime.Today,
					ISOWeek.GetWeekOfYear(date),
					meetingsThatDay));
			}
		}

		private void ExecutePreviousMonth()
		{
			DisplayedMonth = DisplayedMonth.AddMonths(-1);
			LoadMeetings();
		}

		private void ExecuteNextMonth()
		{
			DisplayedMonth = DisplayedMonth.AddMonths(1);
			LoadMeetings();
		}

		private void ExecuteToday()
		{
			DisplayedMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
			LoadMeetings();
		}

		private void ExecuteOpenMeeting(Meeting meeting)
		{
			SelectedMeeting = meeting;
			IsMeetingDetailsVisible = true;
		}

		private void ExecuteCloseMeetingDetails()
		{
			IsMeetingDetailsVisible = false;
			SelectedMeeting = null;
		}

		private void ExecuteOpenCreateMeeting()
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

		private void ExecuteSearchParticipant()
		{
			ParticipantSearchResults.Clear();

			foreach (Customer customer in _customerRepository.Search(ParticipantSearchText))
			{
				ParticipantSearchResults.Add(customer);
			}
		}

		private void ExecuteAddParticipant(Customer customer)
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

		private void ExecuteRemoveParticipant(Customer customer)
		{
			SelectedParticipants.Remove(customer);
		}

		private void ExecuteCreateMeeting()
		{
			List<string> names = new List<string>();

			foreach (Customer participant in SelectedParticipants)
			{
				names.Add(participant.FirstName + " " + participant.LastName);
			}

			names.Add(CurrentEmployee.FirstName + " " + CurrentEmployee.LastName);

			string participantsText = string.Join(", ", names);
			int customerId = SelectedParticipants[0].CustomerId;

			Meeting meeting = new Meeting(0, CurrentEmployee.EmployeeId, customerId, Title, MeetingDate, StartTime, EndTime, Description, participantsText, SelectedPlatform);

			_meetingRepository.Add(meeting);

			IsCreateMeetingVisible = false;
			LoadMeetings();
		}

		private void ExecuteCancelCreate()
		{
			IsCreateMeetingVisible = false;
		}
	}
}
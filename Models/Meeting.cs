using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models
{
	public class Meeting // Et møde i medarbejderens kalender
	{
		public int MeetingId { get; }
		public int EmployeeId { get; set; }
		public int CustomerId { get; } // Kunden, mødet handler om
		public string Title { get; set; }
		public DateTime Date { get; set; }
		public DateTime StartTime { get; set; }
		public DateTime EndTime { get; set; }
		public string MeetingDescription { get; set; }
		public string Participants { get; set; } // Deltagernes navne som tekst, adskilt af komma
		public string MeetingPlatform { get; set; } // fx Microsoft Teams, Zoom eller Fysisk møde

		public Meeting(int meetingId, int employeeId, int customerId, string title,
			DateTime date, DateTime startTime, DateTime endTime,
			string meetingDescription, string participants,
			string meetingPlatform)
		{
			MeetingId = meetingId;
			EmployeeId = employeeId;
			CustomerId = customerId;
			Title = title;
			Date = date;
			StartTime = startTime;
			EndTime = endTime;
			MeetingDescription = meetingDescription;
			Participants = participants;
			MeetingPlatform = meetingPlatform;
		}
	}
}

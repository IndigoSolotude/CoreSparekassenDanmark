using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models
{
	public class Meeting
	{
		public int MeetingId { get; }
		public int EmployeeId { get; set; }
		public int CustomerId { get; }
		public string Title { get; set; }
		public DateTime Date { get; set; }
		public DateTime StartTime { get; set; }
		public DateTime EndTime { get; set; }
		public string MeetingDescription { get; set; }
		public string Participants { get; set; }
		public string MeetingPlatform { get; set; }
		public string Status { get; set; }

		public Meeting(int meetingId, int employeeId, int customerId, string title,
			DateTime date, DateTime startTime, DateTime endTime,
			string meetingDescription, string participants,
			string meetingPlatform, string status)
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
			Status = status;
		}
	}
}

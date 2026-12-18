using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models
{
	public class Meeting // Et møde i medarbejderens kalender
	{
		public int MeetingId { get; }
		public string MeetingTitle { get; set; }
		public DateTime MeetingDate { get; set; }
		public TimeSpan MeetingStartTime { get; set; }
		public TimeSpan MeetingEndTime { get; set; }
		public string MeetingDescription { get; set; }
		public string MeetingParticipants { get; set; } 
		public string MeetingPlatform { get; set; } 

		public Meeting(int meetingId, string meetingTitle, DateTime meetingDate, TimeSpan meetingStartTime, TimeSpan meetingEndTime, string meetingDescription, string meetingParticipants, string meetingPlatform)
		{
			MeetingId = meetingId;
			MeetingTitle = meetingTitle;
			MeetingDate = meetingDate;
			MeetingStartTime = meetingStartTime;
			MeetingEndTime = meetingEndTime;
			MeetingDescription = meetingDescription;
			MeetingParticipants = meetingParticipants;
			MeetingPlatform = meetingPlatform;
		}
	}
}
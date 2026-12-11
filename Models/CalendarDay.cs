using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models
{
	public class CalendarDay
	{
		public DateTime Date { get; }
		public bool IsCurrentMonth { get; }
		public bool IsToday { get; }
		public int WeekNumber { get; }
		public List<Meeting> Meetings { get; }

		public CalendarDay(DateTime date, bool isCurrentMonth, bool isToday,
			int weekNumber, List<Meeting> meetings)
		{
			Date = date;
			IsCurrentMonth = isCurrentMonth;
			IsToday = isToday;
			WeekNumber = weekNumber;
			Meetings = meetings;
		}
	}
}

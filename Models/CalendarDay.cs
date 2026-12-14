using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models
{
	public class CalendarDay // Én dag i kalendergitteret med dens møder
	{
		public DateTime Date { get; }
		public bool IsCurrentMonth { get; } // False for de grå dage fra forrige og næste måned
		public bool IsToday { get; } // True for dags dato
		public int WeekNumber { get; } // Ugenummer, vist i kolonnen yderst til venstre
		public List<Meeting> Meetings { get; } // Dagens møder, sorteret efter starttid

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

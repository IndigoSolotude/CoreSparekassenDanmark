using System;
using System.Collections.Generic;
using System.Text;
using Core.Models;
using Microsoft.Data.SqlClient;

namespace Core.Repositories
{
	public class SqlMeetingRepository : IMeetingRepository
	{
		private readonly string _connectionString;

		private const string SelectColumns =
			"MeetingId, EmployeeId, CustomerId, Title, [Date], StartTime, EndTime, " +
			"MeetingDescription, Participants, MeetingPlatform, Status";

		public SqlMeetingRepository(string connectionString)
		{
			_connectionString = connectionString;
		}

		public void Add(Meeting meeting)
		{
			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "INSERT INTO Meeting (EmployeeId, CustomerId, Title, [Date], " +
						 "StartTime, EndTime, MeetingDescription, Participants, " +
						 "MeetingPlatform, Status) " +
						 "VALUES (@employeeId, @customerId, @title, @date, " +
						 "@startTime, @endTime, @meetingDescription, @participants, " +
						 "@meetingPlatform, @status)";

			using SqlCommand command = new SqlCommand(sql, connection);
			AddParameters(command, meeting);

			command.ExecuteNonQuery();
		}

		public Meeting? GetById(int id)
		{
			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "SELECT " + SelectColumns +
						 " FROM Meeting WHERE MeetingId = @id";

			using SqlCommand command = new SqlCommand(sql, connection);
			command.Parameters.AddWithValue("@id", id);

			using SqlDataReader reader = command.ExecuteReader();

			if (reader.Read())
			{
				return ReadMeeting(reader);
			}

			return null;
		}

		public List<Meeting> GetAll()
		{
			List<Meeting> meetings = new List<Meeting>();

			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "SELECT " + SelectColumns + " FROM Meeting";

			using SqlCommand command = new SqlCommand(sql, connection);
			using SqlDataReader reader = command.ExecuteReader();

			while (reader.Read())
			{
				meetings.Add(ReadMeeting(reader));
			}

			return meetings;
		}

		public List<Meeting> GetByMonth(int employeeId, int year, int month)
		{
			List<Meeting> meetings = new List<Meeting>();

			DateTime firstDay = new DateTime(year, month, 1);
			DateTime firstDayNextMonth = firstDay.AddMonths(1);

			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "SELECT " + SelectColumns +
						 " FROM Meeting WHERE EmployeeId = @employeeId " +
						 "AND [Date] >= @firstDay AND [Date] < @firstDayNextMonth " +
						 "ORDER BY [Date], StartTime";

			using SqlCommand command = new SqlCommand(sql, connection);
			command.Parameters.AddWithValue("@employeeId", employeeId);
			command.Parameters.AddWithValue("@firstDay", firstDay);
			command.Parameters.AddWithValue("@firstDayNextMonth", firstDayNextMonth);

			using SqlDataReader reader = command.ExecuteReader();

			while (reader.Read())
			{
				meetings.Add(ReadMeeting(reader));
			}

			return meetings;
		}

		public void Update(Meeting meeting)
		{
			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "UPDATE Meeting SET EmployeeId = @employeeId, Title = @title, " +
						 "[Date] = @date, StartTime = @startTime, EndTime = @endTime, " +
						 "MeetingDescription = @meetingDescription, " +
						 "Participants = @participants, " +
						 "MeetingPlatform = @meetingPlatform, Status = @status " +
						 "WHERE MeetingId = @meetingId";

			using SqlCommand command = new SqlCommand(sql, connection);
			command.Parameters.AddWithValue("@meetingId", meeting.MeetingId);
			AddParameters(command, meeting);

			command.ExecuteNonQuery();
		}

		public void Delete(int id)
		{
			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "DELETE FROM Meeting WHERE MeetingId = @id";

			using SqlCommand command = new SqlCommand(sql, connection);
			command.Parameters.AddWithValue("@id", id);

			command.ExecuteNonQuery();
		}

		private static void AddParameters(SqlCommand command, Meeting meeting)
		{
			command.Parameters.AddWithValue("@employeeId", meeting.EmployeeId);
			command.Parameters.AddWithValue("@customerId", meeting.CustomerId);
			command.Parameters.AddWithValue("@title", meeting.Title);
			command.Parameters.AddWithValue("@date", meeting.Date);
			command.Parameters.AddWithValue("@startTime", meeting.StartTime);
			command.Parameters.AddWithValue("@endTime", meeting.EndTime);
			command.Parameters.AddWithValue("@meetingDescription", meeting.MeetingDescription);
			command.Parameters.AddWithValue("@participants", meeting.Participants);
			command.Parameters.AddWithValue("@meetingPlatform", meeting.MeetingPlatform);
			command.Parameters.AddWithValue("@status", meeting.Status);
		}

		private static Meeting ReadMeeting(SqlDataReader reader)
		{
			return new Meeting(
				(int)reader["MeetingId"],
				(int)reader["EmployeeId"],
				(int)reader["CustomerId"],
				(string)reader["Title"],
				(DateTime)reader["Date"],
				(DateTime)reader["StartTime"],
				(DateTime)reader["EndTime"],
				reader["MeetingDescription"] as string ?? string.Empty,
				reader["Participants"] as string ?? string.Empty,
				reader["MeetingPlatform"] as string ?? string.Empty,
				(string)reader["Status"]);
		}
	}
}

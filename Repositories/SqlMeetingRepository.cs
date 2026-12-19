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
			"Meeting.MeetingId, MeetingTitle, MeetingDate, MeetingStartTime, MeetingEndTime, " +
			"MeetingDescription, MeetingParticipants, MeetingPlatform";

		public SqlMeetingRepository(string connectionString)
		{
			_connectionString = connectionString;
		}

		public void Add(Meeting meeting)
		{
			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "INSERT INTO Meeting (MeetingTitle, MeetingDate, MeetingStartTime, MeetingEndTime, " +
						 "MeetingDescription, MeetingParticipants, MeetingPlatform) " +
						 "VALUES (@title, @date, @startTime, @endTime, " +
						 "@description, @participants, @platform)";

			using SqlCommand command = new SqlCommand(sql, connection);
			AddParameters(command, meeting);

			command.ExecuteNonQuery();
		}

		public void Add(Meeting meeting, int employeeId) // Gemmer mødet og knytter medarbejderen til det i MeetingEmployee
		{
			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "INSERT INTO Meeting (MeetingTitle, MeetingDate, MeetingStartTime, MeetingEndTime, " +
						 "MeetingDescription, MeetingParticipants, MeetingPlatform) " +
						 "VALUES (@title, @date, @startTime, @endTime, " +
						 "@description, @participants, @platform); " +
						 "INSERT INTO MeetingEmployee (MeetingId, EmployeeId) " +
						 "VALUES (SCOPE_IDENTITY(), @employeeId)";

			using SqlCommand command = new SqlCommand(sql, connection);
			AddParameters(command, meeting);
			command.Parameters.AddWithValue("@employeeId", employeeId);

			command.ExecuteNonQuery();
		}

		public Meeting? GetById(int id)
		{
			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "SELECT " + SelectColumns + " FROM Meeting WHERE Meeting.MeetingId = @id";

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

		public List<Meeting> GetByMonth(int employeeId, int year, int month) // Henter medarbejderens møder via MeetingEmployee
		{
			List<Meeting> meetings = new List<Meeting>();

			DateTime firstDay = new DateTime(year, month, 1);
			DateTime firstDayNextMonth = firstDay.AddMonths(1);

			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "SELECT " + SelectColumns +
						 " FROM Meeting INNER JOIN MeetingEmployee ON Meeting.MeetingId = MeetingEmployee.MeetingId " +
						 "WHERE MeetingEmployee.EmployeeId = @employeeId " +
						 "AND MeetingDate >= @firstDay AND MeetingDate < @firstDayNextMonth " +
						 "ORDER BY MeetingDate, MeetingStartTime";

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

			string sql = "UPDATE Meeting SET MeetingTitle = @title, MeetingDate = @date, " +
						 "MeetingStartTime = @startTime, MeetingEndTime = @endTime, " +
						 "MeetingDescription = @description, " +
						 "MeetingParticipants = @participants, " +
						 "MeetingPlatform = @platform " +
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

			string sql = "DELETE FROM Meeting WHERE MeetingId = @id"; // MeetingEmployee og MeetingCustomer slettes med (ON DELETE CASCADE)

			using SqlCommand command = new SqlCommand(sql, connection);
			command.Parameters.AddWithValue("@id", id);

			command.ExecuteNonQuery();
		}

		private static void AddParameters(SqlCommand command, Meeting meeting)
		{
			command.Parameters.AddWithValue("@title", meeting.MeetingTitle);
			command.Parameters.AddWithValue("@date", meeting.MeetingDate);
			command.Parameters.AddWithValue("@startTime", meeting.MeetingStartTime);
			command.Parameters.AddWithValue("@endTime", meeting.MeetingEndTime);
			command.Parameters.AddWithValue("@description", meeting.MeetingDescription);
			command.Parameters.AddWithValue("@participants", meeting.MeetingParticipants);
			command.Parameters.AddWithValue("@platform", meeting.MeetingPlatform);
		}

		private static Meeting ReadMeeting(SqlDataReader reader)
		{
			return new Meeting(
				(int)reader["MeetingId"],
				(string)reader["MeetingTitle"],
				(DateTime)reader["MeetingDate"],
				(TimeSpan)reader["MeetingStartTime"], // TIME i databasen bliver til TimeSpan
				(TimeSpan)reader["MeetingEndTime"],
				reader["MeetingDescription"] as string ?? string.Empty,
				(string)reader["MeetingParticipants"],
				(string)reader["MeetingPlatform"]);
		}
	}
}
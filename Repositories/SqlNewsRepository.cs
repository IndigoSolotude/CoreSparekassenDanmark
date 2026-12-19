using System;
using System.Collections.Generic;
using System.Text;
using Core.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Core.Repositories
{
	public class SqlNewsRepository : INewsRepository
	{
		private readonly string _connectionString;

		private const string SelectColumns = "NewsId, NewsCategoryId, Title, Content, CreatedDate";

		public SqlNewsRepository(string connectionString)
		{
			_connectionString = connectionString;
		}

		public void Add(News news)
		{
			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "INSERT INTO News (NewsCategoryId, Title, Content, CreatedDate) " + // "StoredProcedureNavn"
						 "VALUES (@newsCategoryId, @title, @content, @createdDate)";

			using SqlCommand command = new SqlCommand(sql, connection);
			AddParameters(command, news);

			command.ExecuteNonQuery();
		}

		public void Add(News news, int employeeId)
		{
			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "INSERT INTO News (NewsCategoryId, Title, Content, CreatedDate) " + // "StoredProcedureNavn"
						 "VALUES (@newsCategoryId, @title, @content, @createdDate); " +
						 "INSERT INTO NewsEmployee (NewsId, EmployeeId) " +
						 "VALUES (SCOPE_IDENTITY(), @employeeId)";

			using SqlCommand command = new SqlCommand(sql, connection);
			AddParameters(command, news);
			command.Parameters.AddWithValue("@employeeId", employeeId);

			command.ExecuteNonQuery();
		}

		public List<NewsCategory> GetCategories()
		{
			List<NewsCategory> categories = new List<NewsCategory>();

			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "SELECT NewsCategoryId, Name FROM NewsCategory";

			using SqlCommand command = new SqlCommand(sql, connection);
			using SqlDataReader reader = command.ExecuteReader();

			while (reader.Read())
			{
				categories.Add(new NewsCategory(
					(int)reader["NewsCategoryId"],
					Enum.Parse<NewsCategoryName>((string)reader["Name"])));
			}

			return categories;
		}

		public News? GetById(int id)
		{
			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "SELECT " + SelectColumns + " FROM News WHERE NewsId = @id";

			using SqlCommand command = new SqlCommand(sql, connection);
			command.Parameters.AddWithValue("@id", id);

			using SqlDataReader reader = command.ExecuteReader();

			if (reader.Read())
			{
				return ReadNews(reader);
			}

			return null;
		}

		public List<News> GetAll()
		{
			List<News> newsList = new List<News>();

			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			using SqlCommand command = new SqlCommand("usp_SearchNews", connection); // Uden parameter giver proceduren alle nyheder
			command.CommandType = CommandType.StoredProcedure; // Fortæller at det er en stored procedure og ikke SQL-tekst

			using SqlDataReader reader = command.ExecuteReader();

			while (reader.Read())
			{
				newsList.Add(ReadNews(reader));
			}

			return newsList;
		}

		public void Update(News news)
		{
			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "UPDATE News SET NewsCategoryId = @newsCategoryId, Title = @title, " +
						 "Content = @content, CreatedDate = @createdDate " +
						 "WHERE NewsId = @newsId";

			using SqlCommand command = new SqlCommand(sql, connection);
			AddParameters(command, news);
			command.Parameters.AddWithValue("@newsId", news.NewsId);

			command.ExecuteNonQuery();
		}

		public void Delete(int id)
		{
			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "DELETE FROM NewsEmployee WHERE NewsId = @id; " + 
			 "DELETE FROM News WHERE NewsId = @id";

			using SqlCommand command = new SqlCommand(sql, connection);
			command.Parameters.AddWithValue("@id", id);

			command.ExecuteNonQuery();
		}

		private static void AddParameters(SqlCommand command, News news)
		{
			command.Parameters.AddWithValue("@newsCategoryId", news.NewsCategoryId);
			command.Parameters.AddWithValue("@title", news.Title);
			command.Parameters.AddWithValue("@content", news.Content);
			command.Parameters.AddWithValue("@createdDate", news.CreatedDate);
		}

		private static News ReadNews(SqlDataReader reader)
		{
			return new News(
				(int)reader["NewsId"],
				(int)reader["NewsCategoryId"],
				(string)reader["Title"],
				(string)reader["Content"],
				(DateTime)reader["CreatedDate"]);
		}
	}
}

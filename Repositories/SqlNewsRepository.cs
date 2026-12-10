using System;
using System.Collections.Generic;
using System.Text;
using Core.Models;
using Microsoft.Data.SqlClient;

namespace Core.Repositories
{
	public class SqlNewsRepository : INewsRepository
	{
		private readonly string _connectionString;

		private const string SelectColumns = "NewsId, CategoryId, Title, Content, CreatedDate";

		public SqlNewsRepository(string connectionString)
		{
			_connectionString = connectionString;
		}

		public void Add(News news)
		{
			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "INSERT INTO News (CategoryId, Title, Content, CreatedDate) " +
						 "VALUES (@categoryId, @title, @content, @createdDate)";

			using SqlCommand command = new SqlCommand(sql, connection);
			AddParameters(command, news);

			command.ExecuteNonQuery();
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

			string sql = "SELECT " + SelectColumns + " FROM News ORDER BY CreatedDate DESC";

			using SqlCommand command = new SqlCommand(sql, connection);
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

			string sql = "UPDATE News SET CategoryId = @categoryId, Title = @title, " +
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

			string sql = "DELETE FROM News WHERE NewsId = @id";

			using SqlCommand command = new SqlCommand(sql, connection);
			command.Parameters.AddWithValue("@id", id);

			command.ExecuteNonQuery();
		}

		private static void AddParameters(SqlCommand command, News news)
		{
			command.Parameters.AddWithValue("@categoryId", news.CategoryId);
			command.Parameters.AddWithValue("@title", news.Title);
			command.Parameters.AddWithValue("@content", news.Content);
			command.Parameters.AddWithValue("@createdDate", news.CreatedDate);
		}

		private static News ReadNews(SqlDataReader reader)
		{
			return new News(
				(int)reader["NewsId"],
				(int)reader["CategoryId"],
				(string)reader["Title"],
				(string)reader["Content"],
				(DateTime)reader["CreatedDate"]);
		}
	}
}

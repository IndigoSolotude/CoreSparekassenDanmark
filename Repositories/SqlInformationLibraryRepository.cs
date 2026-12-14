using System;
using System.Collections.Generic;
using Core.Models;
using Microsoft.Data.SqlClient;

namespace Core.Repositories
{
	public class SqlInformationLibraryRepository : IInformationLibraryRepository
	{
		private readonly string _connectionString;

		private const string DocumentColumns =
			"DocumentId, InformationLibraryId, Title, DocumentCategory, LegalArea, " +
			"LegalSource, LegalReference, EffectiveDate, DocumentStatus, Summary, " +
			"FilePath, RegistrationDate";

		public SqlInformationLibraryRepository(string connectionString)
		{
			_connectionString = connectionString;
		}

		public InformationLibrary? GetById(int id)
		{
			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string librarySql = "SELECT InformationLibraryId FROM InformationLibrary " +
								"WHERE InformationLibraryId = @id";

			using SqlCommand libraryCommand = new SqlCommand(librarySql, connection);
			libraryCommand.Parameters.AddWithValue("@id", id);

			object? result = libraryCommand.ExecuteScalar(); // kun én værdi (f.eks. et id eller et antal).

			if (result == null)
			{
				return null;
			}

			List<Document> documents = new List<Document>();

			string documentSql = "SELECT " + DocumentColumns +
								 " FROM Document WHERE InformationLibraryId = @id";

			using SqlCommand documentCommand = new SqlCommand(documentSql, connection);
			documentCommand.Parameters.AddWithValue("@id", id);

			using SqlDataReader reader = documentCommand.ExecuteReader();

			while (reader.Read())
			{
				documents.Add(ReadDocument(reader));
			}

			return new InformationLibrary(id, documents);
		}

		public void AddDocument(Document document, int employeeId)
		{
			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "INSERT INTO Document (InformationLibraryId, Title, DocumentCategory, " +
						 "LegalArea, LegalSource, LegalReference, EffectiveDate, " +
						 "DocumentStatus, Summary, FilePath, RegistrationDate) " +
						 "VALUES (@informationLibraryId, @title, @documentCategory, " +
						 "@legalArea, @legalSource, @legalReference, @effectiveDate, " +
						 "@documentStatus, @summary, @filePath, @registrationDate); " +
						 "INSERT INTO DocumentEmployee (DocumentId, EmployeeId) " + // Knytter udgiveren til det nye dokument
						 "VALUES (SCOPE_IDENTITY(), @employeeId)"; // SCOPE_IDENTITY() er id'et på dokumentet, der lige blev oprettet

			using SqlCommand command = new SqlCommand(sql, connection);
			AddParameters(command, document);
			command.Parameters.AddWithValue("@employeeId", employeeId);

			command.ExecuteNonQuery();
		}

		public void UpdateDocument(Document document)
		{
			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "UPDATE Document SET Title = @title, " +
						 "DocumentCategory = @documentCategory, LegalArea = @legalArea, " +
						 "LegalSource = @legalSource, LegalReference = @legalReference, " +
						 "EffectiveDate = @effectiveDate, DocumentStatus = @documentStatus, " +
						 "Summary = @summary, FilePath = @filePath " +
						 "WHERE DocumentId = @documentId";

			using SqlCommand command = new SqlCommand(sql, connection);
			command.Parameters.AddWithValue("@documentId", document.DocumentId);
			AddParameters(command, document);

			command.ExecuteNonQuery();
		}

		public void DeleteDocument(int documentId)
		{
			using SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();

			string sql = "DELETE FROM Document WHERE DocumentId = @documentId";

			using SqlCommand command = new SqlCommand(sql, connection);
			command.Parameters.AddWithValue("@documentId", documentId);

			command.ExecuteNonQuery();
		}

		private static void AddParameters(SqlCommand command, Document document)
		{
			command.Parameters.AddWithValue("@informationLibraryId", document.InformationLibraryId);
			command.Parameters.AddWithValue("@title", document.Title);
			command.Parameters.AddWithValue("@documentCategory", document.DocumentCategory);
			command.Parameters.AddWithValue("@legalArea", document.LegalArea);
			command.Parameters.AddWithValue("@legalSource", document.LegalSource);
			command.Parameters.AddWithValue("@legalReference", document.LegalReference);
			command.Parameters.AddWithValue("@effectiveDate", document.EffectiveDate);
			command.Parameters.AddWithValue("@documentStatus", document.DocumentStatus.ToString());
			command.Parameters.AddWithValue("@summary", document.Summary);
			command.Parameters.AddWithValue("@filePath", document.FilePath);
			command.Parameters.AddWithValue("@registrationDate", document.RegistrationDate);
		}

		private static Document ReadDocument(SqlDataReader reader)
		{
			return new Document(
				(int)reader["DocumentId"],
				(int)reader["InformationLibraryId"],
				(string)reader["Title"],
				(string)reader["DocumentCategory"],
				(string)reader["LegalArea"],
				(string)reader["LegalSource"],
				(string)reader["LegalReference"],
				(DateTime)reader["EffectiveDate"],
				Enum.Parse<DocumentStatus>((string)reader["DocumentStatus"]),
				(string)reader["Summary"],
				(string)reader["FilePath"],
				(DateTime)reader["RegistrationDate"]);
		}
	}
}
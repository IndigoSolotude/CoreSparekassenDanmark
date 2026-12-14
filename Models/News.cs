using System;
using System.Collections.Generic;
using System.Text;
namespace Core.Models
{
	public class News // En nyhedspost
	{
		public int NewsId { get; }
		public int NewsCategoryId { get; set; } // Kategorien (Social eller Business) som id
		public string Title { get; set; }
		public string Content { get; set; }
		public DateTime CreatedDate { get; set; }

		public News(int newsId, int newsCategoryId, string title, string content, DateTime createdDate)
		{
			NewsId = newsId;
			NewsCategoryId = newsCategoryId;
			Title = title;
			Content = content;
			CreatedDate = createdDate;
		}
	}
}

using System;
using System.Collections.Generic;
using System.Text;
namespace Core.Models
{
	public class News
	{
		public int NewsId { get; }
		public int CategoryId { get; set; }
		public string Title { get; set; }
		public string Content { get; set; }
		public DateTime CreatedDate { get; set; }

		public News(int newsId, int categoryId, string title, string content, DateTime createdDate)
		{
			NewsId = newsId;
			CategoryId = categoryId;
			Title = title;
			Content = content;
			CreatedDate = createdDate;
		}
	}
}

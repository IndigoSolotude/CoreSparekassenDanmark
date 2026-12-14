using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models
{
	public class NewsCategory // En nyhedskategori
	{
		public int NewsCategoryId { get; }
		public NewsCategoryName Name { get; } // Social eller Business

		public NewsCategory(int newsCategoryId, NewsCategoryName name)
		{
			NewsCategoryId = newsCategoryId;
			Name = name;
		}
	}
}

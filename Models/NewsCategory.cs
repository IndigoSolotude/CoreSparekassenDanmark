using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models
{
	public class NewsCategory
	{
		public int NewsCategoryId { get; }
		public NewsCategoryName Name { get; }

		public NewsCategory(int newsCategoryId, NewsCategoryName name)
		{
			NewsCategoryId = newsCategoryId;
			Name = name;
		}
	}
}

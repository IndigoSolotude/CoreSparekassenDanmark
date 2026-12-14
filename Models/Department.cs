using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models
{
	public class Department // En afdeling i banken
	{
		public int DepartmentId { get; }
		public int InformationLibraryId { get; } // Det informationsbibliotek afdelingen bruger
		public string DepartmentName { get; set; }

		public Department(int departmentId, int informationLibraryId, string departmentName)
		{
			DepartmentId = departmentId;
			InformationLibraryId = informationLibraryId;
			DepartmentName = departmentName;
		}
	}
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models
{
	public class Department // En afdeling i banken
	{
		public int DepartmentId { get; }
		public int InformationLibraryId { get; } // Det informationsbibliotek, afdelingen bruger
		public string DepartmentName { get; set; }
		public string DepartmentAddress { get; set; }
		public string DepartmentPostalCode { get; set; }
		public string DepartmentCity { get; set; }
		public string DepartmentPhoneNumber { get; set; }
		public string DepartmentEmail { get; set; }

		public Department(int departmentId, int informationLibraryId,
			string departmentName, string departmentAddress,
			string departmentPostalCode, string departmentCity,
			string departmentPhoneNumber, string departmentEmail)
		{
			DepartmentId = departmentId;
			InformationLibraryId = informationLibraryId;
			DepartmentName = departmentName;
			DepartmentAddress = departmentAddress;
			DepartmentPostalCode = departmentPostalCode;
			DepartmentCity = departmentCity;
			DepartmentPhoneNumber = departmentPhoneNumber;
			DepartmentEmail = departmentEmail;
		}
	}
}

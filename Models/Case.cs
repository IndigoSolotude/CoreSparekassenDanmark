using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models
{
	public class Case
	{
		public int CaseId { get; }
		public int CustomerId { get; }
		public int EmployeeId { get; set; }
		public string CaseType { get; set; }
		public string CaseName { get; set; }
		public string Description { get; set; }
		public string Notes { get; set; }
		public DateTime CreationDate { get; }
		public DateTime? UpdatedDate { get; set; }
		public string Status { get; set; }
		public AssignedDepartment? AssignedDepartment { get; set; }
		public DateTime? DueDate { get; set; }

		public Case(int caseId, int customerId, int employeeId, string caseType,
			string caseName, string description, string notes, DateTime creationDate,
			DateTime? updatedDate, string status, AssignedDepartment? assignedDepartment,
			DateTime? dueDate)
		{
			CaseId = caseId;
			CustomerId = customerId;
			EmployeeId = employeeId;
			CaseType = caseType;
			CaseName = caseName;
			Description = description;
			Notes = notes;
			CreationDate = creationDate;
			UpdatedDate = updatedDate;
			Status = status;
			AssignedDepartment = assignedDepartment;
			DueDate = dueDate;
		}
	}
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models
{
	public class Case // En sag om en kunde, behandlet af en medarbejder
	{
		public int CaseId { get; }
		public int CustomerId { get; }
		public int EmployeeId { get; set; } // Medarbejderen der har sagen
		public string CaseName { get; set; }
		public string Description { get; set; }
		public string Notes { get; set; }
		public DateTime CreationDate { get; }
		public DateTime? UpdatedDate { get; set; } // ? fordi sagen måske aldrig er opdateret
		public string Status { get; set; }
		public AssignedDepartment? AssignedDepartment { get; set; } // ? fordi sagen ikke nødvendigvis er sendt til en afdeling
		public DateTime? DueDate { get; set; } // ? fordi en sag ikke altid har en frist

		public Case(int caseId, int customerId, int employeeId, string caseName, string description, string notes, DateTime creationDate, DateTime? updatedDate, string status, AssignedDepartment? assignedDepartment, DateTime? dueDate)
		{
			CaseId = caseId;
			CustomerId = customerId;
			EmployeeId = employeeId;
			CaseName = caseName;
			Description = description;
			Notes = notes;
			CreationDate = creationDate;
			UpdatedDate = updatedDate;
			Status = status;
			AssignedDepartment = assignedDepartment;
			DueDate = dueDate;
		}

		// En sag er overskredet
		public bool IsOverdue
		{
			get
			{
				if (DueDate == null || Status == "Completed")
				{
					return false;
				}

				return DueDate.Value.Date < DateTime.Today;
			}
		}
	}
}

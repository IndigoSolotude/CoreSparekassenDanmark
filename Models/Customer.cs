using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models
{
    public class Customer // En kunde i banken
    {
        public int CustomerId { get; }
        public int EmployeeId { get; } // Som vi snakkede om - Dette bliver kundens rådgiver (altså vores Advisor login)
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
		public CustomerStatus Status { get; set; }
		public string SSN { get; set; } // CPR-nummer
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public string ZipCode { get; set; }
        public string City { get; set; }
        public DateTime RegistrationDate { get; set; }
		public bool CustomerType { get; set; } // true = Business, false = Private // Databasen

		public Customer(int customerId, int employeeId, string firstName, string lastName, string email, CustomerStatus status, string ssn, string phoneNumber, string address, string zipCode, string city, DateTime registrationDate, bool customerType)
		{
            CustomerId = customerId;
            EmployeeId = employeeId;
			FirstName = firstName;
            LastName = lastName;
            Email = email;
            Status = status;
            SSN = ssn;
            PhoneNumber = phoneNumber;
            Address = address;
            ZipCode = zipCode;
            City = city;
            RegistrationDate = registrationDate;
            CustomerType = customerType;
        }
    }
}

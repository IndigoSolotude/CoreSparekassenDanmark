USE SparekassenDB;
GO

-- 1. InformationLibrary
INSERT INTO InformationLibrary DEFAULT VALUES;
GO

-- 2. Department 
INSERT INTO Department (DepartmentName, InformationLibraryId)
VALUES 
('Production', 1),
('Credit', 1),
('Compliance', 1),
('Legal', 1),
('Administration', 1);
GO

-- 3.Employee
INSERT INTO Employee (EmployeeFirstName, EmployeeLastName, EmployeeEmail, EmployeePhoneNumber, Position, UserName, DepartmentId)
VALUES
('Lars', 'Mikkelsen', 'lm@sparekassen.dk', '11223344', 'Administration', 'lm', 5),
('Stefan', 'Nielsen', 'sn@sparekassen.dk', '98765432', 'Advisor', 'sn', 1),
('Diana', 'Voyens', 'dv@sparekassen.dk', '75989482', 'Trainee', 'dv', 1);
GO
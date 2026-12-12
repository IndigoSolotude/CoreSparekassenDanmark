USE SparekassenDB;
GO

CREATE TABLE Employee(
EmployeeId INT IDENTITY (1,1) NOT NULL,
DepartmentId INT NOT NULL, --FK
FirstName NVARCHAR(200) NOT NULL,
LastName NVARCHAR(200) NOT NULL,
Email NVARCHAR(200) NOT NULL,
PhoneNumber NVARCHAR(30) NOT NULL,
Position NVARCHAR(100) NOT NULL,
UserName NVARCHAR(100) NOT NULL,
PassWordHash NVARCHAR(250) NOT NULL,
CONSTRAINT PK_Employee PRIMARY KEY (EmployeeId),
CONSTRAINT FK_Employee_Department FOREIGN KEY (DepartmentId)
REFERENCES Department(DepartmentId),
CONSTRAINT UQ_Employee_Email UNIQUE(Email),
CONSTRAINT UQ_Employee_UserName UNIQUE (UserName)
);
GO

EXEC sp_rename 'Employee.FirstName', 'EmployeeFirstName', 'COLUMN';

EXEC sp_rename 'Employee.LastName', 'EmployeeLastName', 'COLUMN';

EXEC sp_rename 'Employee.Email', 'EmployeeEmail', 'COLUMN';

EXEC sp_rename 'Employee.PhoneNumber', 'EmployeePhoneNumber', 'COLUMN';
GO

ALTER TABLE Employee DROP COLUMN PassWordHash;

ALTER TABLE Employee ADD CONSTRAINT CK_Employee_Position CHECK (Position IN ('Administration', 'Advisor', 'Trainee'));
GO
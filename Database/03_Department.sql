USE SparekassenDB;
GO

CREATE TABLE Department(
DepartmentId INT IDENTITY(1,1) NOT NULL,
InformationLibraryId INT NOT NULL,	--FK
Name NVARCHAR(250) NOT NULL,
Address NVARCHAR(250) NOT NULL,
PostalCode NVARCHAR(200) NOT NULL,
City NVARCHAR(200) NOT NULL,
PhoneNumber NVARCHAR(30) NOT NULL,
Email NVARCHAR(200) NOT NULL,
CONSTRAINT PK_Department PRIMARY KEY (DepartmentId),
CONSTRAINT FK_Department_InformationLibrary FOREIGN KEY (InformationLibraryId)
REFERENCES InformationLibrary(InformationLibraryId)
);
GO

EXEC sp_rename 'Department.Name', 'DepartmentName', 'COLUMN';

EXEC sp_rename 'Department.Address', 'DepartmentAddress', 'COLUMN';

EXEC sp_rename 'Department.PostalCode', 'DepartmentPostalCode', 'COLUMN';

EXEC sp_rename 'Department.City', 'DepartmentCity', 'COLUMN';

EXEC sp_rename 'Department.PhoneNumber', 'DepartmentPhoneNumber', 'COLUMN';

EXEC sp_rename 'Department.Email', 'DepartmentEmail', 'COLUMN';
GO

ALTER TABLE Department DROP COLUMN DepartmentAddress, DepartmentPostalCode, DepartmentCity, DepartmentPhoneNumber, DepartmentEmail;
GO

ALTER TABLE Department ADD CONSTRAINT CK_Department CHECK (DepartmentName IN ('Production', 'Credit', 'Compliance', 'Legal', 'Administration'));
GO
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
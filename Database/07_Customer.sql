USE SparekassenDB;
GO

CREATE TABLE Customer(
CustomerId INT IDENTITY(1,1) NOT NULL,
EmployeeId INT NOT NULL, --FK
CustomerFirstName NVARCHAR(200) NOT NULL,
CustomerLastName NVARCHAR(200) NOT NULL,
CustomerEmail NVARCHAR(200) NOT NULL,
CustomerStatus NVARCHAR (50) NOT NULL,
SSN NVARCHAR(50) NOT NULL,
CustomerPhoneNumber NVARCHAR(50) NULL,
CustomerAddress NVARCHAR(250) NULL,
CustomerZipCode NVARCHAR(20) NULL,
CustomerCity NVARCHAR(250) NULL,
RegistrationDate DATETIME2 NOT NULL CONSTRAINT DF_Customer_RegistrationDate DEFAULT SYSDATETIME(),
CustomerType BIT NOT NULL, --1 = Business, 0 = Private 
CONSTRAINT PK_Customer PRIMARY KEY (CustomerId),
CONSTRAINT FK_Customer_Employee FOREIGN KEY (EmployeeId)
REFERENCES Employee(EmployeeId),
CONSTRAINT CK_Customer_CustomerStatus CHECK (CustomerStatus IN ('Active', 'InActive', 'Onboarding')),
CONSTRAINT UQ_Customer_SSN UNIQUE(SSN)
);
GO
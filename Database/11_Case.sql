USE SparekassenDB;
GO

CREATE TABLE [Case](
CaseId INT IDENTITY(1,1) NOT NULL,
CustomerId INT NOT NULL, --FK
EmployeeId INT NOT NULL, --FK
CaseName NVARCHAR(250) NOT NULL,
CaseDescription NVARCHAR(MAX) NOT NULL,
CaseNotes NVARCHAR(MAX) NULL,
CaseCreationDate DATETIME2 NOT NULL CONSTRAINT DF_Case_CaseCreationDate DEFAULT SYSDATETIME(),
CaseUpdatedDate DATETIME2 NOT NULL CONSTRAINT DF_Case_CaseUpdatedDate DEFAULT SYSDATETIME(),
CaseStatus NVARCHAR(50) NOT NULL,
CaseAssignedDepartment NVARCHAR(50) NULL,
CaseDueDate DATETIME2 NULL,
CONSTRAINT PK_Case PRIMARY KEY (CaseId),
CONSTRAINT FK_Case_Customer FOREIGN KEY (CustomerId)
REFERENCES Customer(CustomerId),
CONSTRAINT FK_Case_Employee FOREIGN KEY (EmployeeId)
REFERENCES Employee(EmployeeId),
CONSTRAINT CK_Case_CaseStatus CHECK (CaseStatus IN ('New', 'Pending', 'Completed')),
CONSTRAINT CK_Case_CaseAssignedDepartment CHECK (CaseAssignedDepartment IN ('Production', 'Housing', 'Investment', 'Pension', 'LocalBranch', 'Credit', 'Compliance', 'Legal', 'IT', 'Administration'))
);
GO

ALTER TABLE [Case] DROP CONSTRAINT CK_Case_CaseAssignedDepartment;
GO
ALTER TABLE [Case] ADD CONSTRAINT CK_Case_CaseAssignedDepartment CHECK (CaseAssignedDepartment IN ('Production', 'Credit', 'Compliance', 'Legal', 'Administration'));
GO
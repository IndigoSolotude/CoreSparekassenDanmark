USE SparekassenDB;
GO

CREATE TABLE DocumentEmployee(
DocumentId INT NOT NULL,
EmployeeId INT NOT NULL,
CONSTRAINT PK_DocumentEmployee PRIMARY KEY (DocumentId, EmployeeId),
CONSTRAINT FK_DocumentEmployee_Employee FOREIGN KEY (EmployeeId)
REFERENCES Employee(EmployeeId),
CONSTRAINT FK_DocumentEmployee_Document FOREIGN KEY (DocumentId)
REFERENCES Document(DocumentId)
);
GO

ALTER TABLE DocumentEmployee DROP CONSTRAINT FK_DocumentEmployee_Document;

ALTER TABLE DocumentEmployee ADD CONSTRAINT FK_DocumentEmployee_Document FOREIGN KEY (DocumentId)
REFERENCES Document(DocumentId) ON DELETE CASCADE;
GO
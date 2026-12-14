/*
FORMÅL
Sporbarhed: hver gang en række oprettes, ændres eller slettes i en af bankens
vigtigste tabeller, skriver databasen automatisk en linje i AuditLog.

HVORDAN DET VIRKER
- En trigger er kode, som SQL Server selv kører, når der sker en INSERT, UPDATE
  eller DELETE i tabellen. Den kan ikke springes over, og brugeren behøver ikke
  gøre noget.
- I en trigger findes to midlertidige tabeller: inserted (de nye rækker) og
  deleted (de gamle eller slettede rækker). Ud fra dem afgør triggeren, hvad der
  skete:
    INSERT: rækken findes i inserted, men ikke i deleted
    UPDATE: rækken findes i begge
    DELETE: rækken findes i deleted, men ikke i inserted
- En trigger kører én gang pr. sætning, ikke pr. række. Derfor bruges
  INSERT ... SELECT, så alle berørte rækker logges på én gang.
- AuditLog gemmer tabelnavn, handling og rækkens id. Hvem og hvornår sættes af
  DEFAULT i AuditLog (ORIGINAL_LOGIN() og SYSDATETIME()), så loggen viser det
  login, der foretog ændringen, f.eks. lm eller sn. Loginnavnet svarer til
  Employee.UserName.
- Brugerne har ingen rettigheder på AuditLog. Triggeren skriver i den, fordi
  tabellerne og AuditLog har samme ejer (ownership chaining), så loggen kan ikke
  ændres af medarbejderne.

BEMÆRK
- AuditLog gemmer ikke selve indholdet af rækkerne (f.eks. en slettet sags
  tekst), kun at noget skete, hvor og af hvem. Det er et bevidst valg for at
  undgå, at personoplysninger (f.eks. CPR) havner i loggen.
*/

USE SparekassenDB;
GO

--============Case===============
CREATE TRIGGER trg_Case_Audit ON [Case]
AFTER INSERT, UPDATE, DELETE 
AS
BEGIN
SET NOCOUNT ON;

--INSTERT
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'Case', 'INSERT', i.CaseId
FROM inserted i
WHERE NOT EXISTS (SELECT 1 FROM deleted d WHERE d.CaseId = i.CaseId);

--UPDATE
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'Case', 'UPDATE', i.CaseId
FROM inserted i
WHERE EXISTS (SELECT 1 FROM deleted d WHERE d.CaseId = i.CaseId);

--DELETE 
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'Case', 'DELETE', d.CaseId
FROM deleted d
WHERE NOT EXISTS (SELECT 1 FROM inserted i WHERE i.CaseId = d.CaseId);
END
GO  

--============Customer===============
CREATE TRIGGER trg_Customer_Audit ON Customer
AFTER INSERT, UPDATE, DELETE 
AS
BEGIN
SET NOCOUNT ON;

--INSTERT
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'Customer', 'INSERT', i.CustomerId
FROM inserted i
WHERE NOT EXISTS (SELECT 1 FROM deleted d WHERE d.CustomerId = i.CustomerId);

--UPDATE
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'Customer', 'UPDATE', i.CustomerId
FROM inserted i
WHERE EXISTS (SELECT 1 FROM deleted d WHERE d.CustomerId = i.CustomerId);

--DELETE 
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'Customer', 'DELETE', d.CustomerId
FROM deleted d
WHERE NOT EXISTS (SELECT 1 FROM inserted i WHERE i.CustomerId = d.CustomerId);
END
GO  

--============Account===============
CREATE TRIGGER trg_Account_Audit ON Account
AFTER INSERT, UPDATE, DELETE 
AS
BEGIN
SET NOCOUNT ON;

--INSTERT
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'Account', 'INSERT', i.AccountId
FROM inserted i
WHERE NOT EXISTS (SELECT 1 FROM deleted d WHERE d.AccountId = i.AccountId);

--UPDATE
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'Account', 'UPDATE', i.AccountId
FROM inserted i
WHERE EXISTS (SELECT 1 FROM deleted d WHERE d.AccountId = i.AccountId);

--DELETE 
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'Account', 'DELETE', d.AccountId
FROM deleted d
WHERE NOT EXISTS (SELECT 1 FROM inserted i WHERE i.AccountId = d.AccountId);
END
GO  

--============AvailableAmount===============
CREATE TRIGGER trg_AvailableAmount_Audit ON AvailableAmount
AFTER INSERT, UPDATE, DELETE 
AS
BEGIN
SET NOCOUNT ON;

--INSTERT
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'AvailableAmount', 'INSERT', i.AvailableAmountId
FROM inserted i
WHERE NOT EXISTS (SELECT 1 FROM deleted d WHERE d.AvailableAmountId = i.AvailableAmountId);

--UPDATE
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'AvailableAmount', 'UPDATE', i.AvailableAmountId
FROM inserted i
WHERE EXISTS (SELECT 1 FROM deleted d WHERE d.AvailableAmountId = i.AvailableAmountId);

--DELETE 
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'AvailableAmount', 'DELETE', d.AvailableAmountId
FROM deleted d
WHERE NOT EXISTS (SELECT 1 FROM inserted i WHERE i.AvailableAmountId = d.AvailableAmountId);
END
GO  

--============Transaction===============
CREATE TRIGGER trg_Transaction_Audit ON [Transaction]
AFTER INSERT, UPDATE, DELETE 
AS
BEGIN
SET NOCOUNT ON;

--INSTERT
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'Transaction', 'INSERT', i.TransactionId
FROM inserted i
WHERE NOT EXISTS (SELECT 1 FROM deleted d WHERE d.TransactionId = i.TransactionId);

--UPDATE
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'Transaction', 'UPDATE', i.TransactionId
FROM inserted i
WHERE EXISTS (SELECT 1 FROM deleted d WHERE d.TransactionId = i.TransactionId);

--DELETE 
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'Transaction', 'DELETE', d.TransactionId
FROM deleted d
WHERE NOT EXISTS (SELECT 1 FROM inserted i WHERE i.TransactionId = d.TransactionId);
END
GO  

--============FixedTransfer===============
CREATE TRIGGER trg_FixedTransfer_Audit ON FixedTransfer
AFTER INSERT, UPDATE, DELETE 
AS
BEGIN
SET NOCOUNT ON;

--INSTERT
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'FixedTransfer', 'INSERT', i.FixedTransferId
FROM inserted i
WHERE NOT EXISTS (SELECT 1 FROM deleted d WHERE d.FixedTransferId = i.FixedTransferId);

--UPDATE
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'FixedTransfer', 'UPDATE', i.FixedTransferId
FROM inserted i
WHERE EXISTS (SELECT 1 FROM deleted d WHERE d.FixedTransferId = i.FixedTransferId);

--DELETE 
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'FixedTransfer', 'DELETE', d.FixedTransferId
FROM deleted d
WHERE NOT EXISTS (SELECT 1 FROM inserted i WHERE i.FixedTransferId = d.FixedTransferId);
END
GO 

--============Meeting===============
CREATE TRIGGER trg_Meeting_Audit ON Meeting
AFTER INSERT, UPDATE, DELETE 
AS
BEGIN
SET NOCOUNT ON;

--INSTERT
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'Meeting', 'INSERT', i.MeetingId
FROM inserted i
WHERE NOT EXISTS (SELECT 1 FROM deleted d WHERE d.MeetingId = i.MeetingId);

--UPDATE
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'Meeting', 'UPDATE', i.MeetingId
FROM inserted i
WHERE EXISTS (SELECT 1 FROM deleted d WHERE d.MeetingId = i.MeetingId);

--DELETE 
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'Meeting', 'DELETE', d.MeetingId
FROM deleted d
WHERE NOT EXISTS (SELECT 1 FROM inserted i WHERE i.MeetingId = d.MeetingId);
END
GO 

--============News===============
CREATE TRIGGER trg_News_Audit ON News
AFTER INSERT, UPDATE, DELETE 
AS
BEGIN
SET NOCOUNT ON;

--INSTERT
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'News', 'INSERT', i.NewsId
FROM inserted i
WHERE NOT EXISTS (SELECT 1 FROM deleted d WHERE d.NewsId = i.NewsId);

--UPDATE
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'News', 'UPDATE', i.NewsId
FROM inserted i
WHERE EXISTS (SELECT 1 FROM deleted d WHERE d.NewsId = i.NewsId);

--DELETE 
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'News', 'DELETE', d.NewsId
FROM deleted d
WHERE NOT EXISTS (SELECT 1 FROM inserted i WHERE i.NewsId = d.NewsId);
END
GO 

--============Document===============
CREATE TRIGGER trg_Document_Audit ON Document
AFTER INSERT, UPDATE, DELETE 
AS
BEGIN
SET NOCOUNT ON;

--INSTERT
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'Document', 'INSERT', i.DocumentId
FROM inserted i
WHERE NOT EXISTS (SELECT 1 FROM deleted d WHERE d.DocumentId = i.DocumentId);

--UPDATE
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'Document', 'UPDATE', i.DocumentId
FROM inserted i
WHERE EXISTS (SELECT 1 FROM deleted d WHERE d.DocumentId = i.DocumentId);

--DELETE 
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'Document', 'DELETE', d.DocumentId
FROM deleted d
WHERE NOT EXISTS (SELECT 1 FROM inserted i WHERE i.DocumentId = d.DocumentId);
END
GO 

--============Employee===============
CREATE TRIGGER trg_Employee_Audit ON Employee
AFTER INSERT, UPDATE, DELETE 
AS
BEGIN
SET NOCOUNT ON;

--INSTERT
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'Employee', 'INSERT', i.EmployeeId
FROM inserted i
WHERE NOT EXISTS (SELECT 1 FROM deleted d WHERE d.EmployeeId = i.EmployeeId);

--UPDATE
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'Employee', 'UPDATE', i.EmployeeId
FROM inserted i
WHERE EXISTS (SELECT 1 FROM deleted d WHERE d.EmployeeId = i.EmployeeId);

--DELETE 
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'Employee', 'DELETE', d.EmployeeId
FROM deleted d
WHERE NOT EXISTS (SELECT 1 FROM inserted i WHERE i.EmployeeId = d.EmployeeId);
END
GO 

--============Department===============
CREATE TRIGGER trg_Department_Audit ON Department
AFTER INSERT, UPDATE, DELETE 
AS
BEGIN
SET NOCOUNT ON;

--INSTERT
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'Department', 'INSERT', i.DepartmentId
FROM inserted i
WHERE NOT EXISTS (SELECT 1 FROM deleted d WHERE d.DepartmentId = i.DepartmentId);

--UPDATE
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'Department', 'UPDATE', i.DepartmentId
FROM inserted i
WHERE EXISTS (SELECT 1 FROM deleted d WHERE d.DepartmentId = i.DepartmentId);

--DELETE 
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'Department', 'DELETE', d.DepartmentId
FROM deleted d
WHERE NOT EXISTS (SELECT 1 FROM inserted i WHERE i.DepartmentId = d.DepartmentId);
END
GO 

--============NewsCategory===============
CREATE TRIGGER trg_NewsCategory_Audit ON NewsCategory
AFTER INSERT, UPDATE, DELETE 
AS
BEGIN
SET NOCOUNT ON;

--INSTERT
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'NewsCategory', 'INSERT', i.NewsCategoryId
FROM inserted i
WHERE NOT EXISTS (SELECT 1 FROM deleted d WHERE d.NewsCategoryId = i.NewsCategoryId);

--UPDATE
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'NewsCategory', 'UPDATE', i.NewsCategoryId
FROM inserted i
WHERE EXISTS (SELECT 1 FROM deleted d WHERE d.NewsCategoryId = i.NewsCategoryId);

--DELETE 
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'NewsCategory', 'DELETE', d.NewsCategoryId
FROM deleted d
WHERE NOT EXISTS (SELECT 1 FROM inserted i WHERE i.NewsCategoryId = d.NewsCategoryId);
END
GO 

--============InformationLibrary===============
CREATE TRIGGER trg_InformationLibrary_Audit ON InformationLibrary
AFTER INSERT, UPDATE, DELETE 
AS
BEGIN
SET NOCOUNT ON;

--INSTERT
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'InformationLibrary', 'INSERT', i.InformationLibraryId
FROM inserted i
WHERE NOT EXISTS (SELECT 1 FROM deleted d WHERE d.InformationLibraryId = i.InformationLibraryId);

--UPDATE
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'InformationLibrary', 'UPDATE', i.InformationLibraryId
FROM inserted i
WHERE EXISTS (SELECT 1 FROM deleted d WHERE d.InformationLibraryId = i.InformationLibraryId);

--DELETE 
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'InformationLibrary', 'DELETE', d.InformationLibraryId
FROM deleted d
WHERE NOT EXISTS (SELECT 1 FROM inserted i WHERE i.InformationLibraryId = d.InformationLibraryId);
END
GO 

--============NewsEmployee===============
CREATE TRIGGER trg_NewsEmployee_Audit ON NewsEmployee
AFTER INSERT, UPDATE, DELETE 
AS
BEGIN
SET NOCOUNT ON;

--INSTERT
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'NewsEmployee', 'INSERT', i.NewsId
FROM inserted i
WHERE NOT EXISTS (SELECT 1 FROM deleted d WHERE d.NewsId = i.NewsId AND d.EmployeeId = i.EmployeeId);

--UPDATE
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'NewsEmployee', 'UPDATE', i.NewsId
FROM inserted i
WHERE EXISTS (SELECT 1 FROM deleted d WHERE d.NewsId = i.NewsId AND d.EmployeeId = i.EmployeeId);

--DELETE 
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'NewsEmployee', 'DELETE', d.NewsId
FROM deleted d
WHERE NOT EXISTS (SELECT 1 FROM inserted i WHERE i.NewsId = d.NewsId AND i.EmployeeId = d.EmployeeId);
END
GO 

--============DocumentEmployee===============
CREATE TRIGGER trg_DocumentEmployee_Audit ON DocumentEmployee
AFTER INSERT, UPDATE, DELETE 
AS
BEGIN
SET NOCOUNT ON;

--INSTERT
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'DocumentEmployee', 'INSERT', i.DocumentId
FROM inserted i
WHERE NOT EXISTS (SELECT 1 FROM deleted d WHERE d.DocumentId = i.DocumentId AND d.EmployeeId = i.EmployeeId);

--UPDATE
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'DocumentEmployee', 'UPDATE', i.DocumentId
FROM inserted i
WHERE EXISTS (SELECT 1 FROM deleted d WHERE d.DocumentId = i.DocumentId AND d.EmployeeId = i.EmployeeId);

--DELETE 
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'DocumentEmployee', 'DELETE', d.DocumentId
FROM deleted d
WHERE NOT EXISTS (SELECT 1 FROM inserted i WHERE i.DocumentId = d.DocumentId AND i.EmployeeId = d.EmployeeId);
END
GO

--============MeetingEmployee===============
CREATE TRIGGER trg_MeetingEmployee_Audit ON MeetingEmployee
AFTER INSERT, UPDATE, DELETE 
AS
BEGIN
SET NOCOUNT ON;

--INSTERT
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'MeetingEmployee', 'INSERT', i.MeetingId
FROM inserted i
WHERE NOT EXISTS (SELECT 1 FROM deleted d WHERE d.MeetingId = i.MeetingId AND d.EmployeeId = i.EmployeeId);

--UPDATE
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'MeetingEmployee', 'UPDATE', i.MeetingId
FROM inserted i
WHERE EXISTS (SELECT 1 FROM deleted d WHERE d.MeetingId = i.MeetingId AND d.EmployeeId = i.EmployeeId);

--DELETE 
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'MeetingEmployee', 'DELETE', d.MeetingId
FROM deleted d
WHERE NOT EXISTS (SELECT 1 FROM inserted i WHERE i.MeetingId = d.MeetingId AND i.EmployeeId = d.EmployeeId);
END
GO

--============MeetingCustomer===============
CREATE TRIGGER trg_MeetingCustomer_Audit ON MeetingCustomer
AFTER INSERT, UPDATE, DELETE 
AS
BEGIN
SET NOCOUNT ON;

--INSTERT
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'MeetingCustomer', 'INSERT', i.MeetingId
FROM inserted i
WHERE NOT EXISTS (SELECT 1 FROM deleted d WHERE d.MeetingId = i.MeetingId AND d.CustomerId = i.CustomerId);

--UPDATE
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'MeetingCustomer', 'UPDATE', i.MeetingId
FROM inserted i
WHERE EXISTS (SELECT 1 FROM deleted d WHERE d.MeetingId = i.MeetingId AND d.CustomerId = i.CustomerId);

--DELETE 
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'MeetingCustomer', 'DELETE', d.MeetingId
FROM deleted d
WHERE NOT EXISTS (SELECT 1 FROM inserted i WHERE i.MeetingId = d.MeetingId AND i.CustomerId = d.CustomerId);
END
GO


--============AvailableAmount - ændring ===============
ALTER TRIGGER trg_AvailableAmount_Audit ON AvailableAmount
AFTER INSERT, UPDATE, DELETE 
AS
BEGIN
SET NOCOUNT ON;

--INSTERT
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'AvailableAmount', 'INSERT', i.AvailableAmountId
FROM inserted i
WHERE NOT EXISTS (SELECT 1 FROM deleted d WHERE d.AvailableAmountId = i.AvailableAmountId);

--UPDATE
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'AvailableAmount', 'UPDATE', i.AvailableAmountId
FROM inserted i
WHERE EXISTS (SELECT 1 FROM deleted d WHERE d.AvailableAmountId = i.AvailableAmountId);

--DELETE 
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'AvailableAmount', 'DELETE', d.AvailableAmountId
FROM deleted d
WHERE NOT EXISTS (SELECT 1 FROM inserted i WHERE i.AvailableAmountId = d.AvailableAmountId);

--Ændring
UPDATE a
SET AvailableAmountUpdatedDate = SYSDATETIME()
FROM AvailableAmount a
JOIN inserted i ON a.AvailableAmountId = i.AvailableAmountId
WHERE EXISTS (SELECT 1 FROM deleted d WHERE d.AvailableAmountId = i.AvailableAmountId);
END
GO  


--============Case - ændring===============
ALTER TRIGGER trg_Case_Audit ON [Case]
AFTER INSERT, UPDATE, DELETE 
AS
BEGIN
SET NOCOUNT ON;

--INSERT
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'Case', 'INSERT', i.CaseId
FROM inserted i
WHERE NOT EXISTS (SELECT 1 FROM deleted d WHERE d.CaseId = i.CaseId);

--UPDATE
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'Case', 'UPDATE', i.CaseId
FROM inserted i
WHERE EXISTS (SELECT 1 FROM deleted d WHERE d.CaseId = i.CaseId);

--DELETE 
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'Case', 'DELETE', d.CaseId
FROM deleted d
WHERE NOT EXISTS (SELECT 1 FROM inserted i WHERE i.CaseId = d.CaseId);

--Ændring
UPDATE c
SET CaseUpdatedDate = SYSDATETIME()
FROM [Case] c
JOIN inserted i ON c.CaseId = i.CaseId
WHERE EXISTS (SELECT 1 FROM deleted d WHERE d.CaseId = i.CaseId);
END
GO  
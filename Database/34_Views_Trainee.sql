USE SparekassenDB;
GO

--1. Udvid den eksisterende vw_CustomerBasic
ALTER VIEW vw_CustomerBasic 
AS
SELECT CustomerId, CustomerFirstName, CustomerLastName, CustomerStatus, CustomerType, RegistrationDate
FROM Customer;
GO

--2. Konti
CREATE VIEW vw_AccountBasic
AS 
SELECT AccountId, CustomerId, AccountName, AccountStatus
FROM Account;
GO

--3. Sager
CREATE VIEW vw_CaseBasic
AS
SELECT CaseId, CustomerId, CaseName, CaseStatus, CaseAssignedDepartment, CaseCreationDate, CaseUpdatedDate, CaseDueDate
FROM [Case]
GO

--4. Møder
CREATE VIEW vw_MeetingBasic
AS
SELECT MeetingId, MeetingTitle, MeetingDate, MeetingStartTime, MeetingEndTime, MeetingPlatform, MeetingParticipants
FROM Meeting
GO

GRANT SELECT ON vw_AccountBasic TO TraineeRole;
GRANT SELECT ON vw_CaseBasic TO TraineeRole;
GRANT SELECT ON vw_MeetingBasic TO TraineeRole;
GO
USE SparekassenDB;
GO

CREATE PROCEDURE usp_GetCurrentEmployee
AS
BEGIN
SET NOCOUNT ON;
SELECT EmployeeId, EmployeeFirstName,EmployeeLastName, EmployeeEmail, EmployeePhoneNumber, Position, UserName
FROM Employee
WHERE UserName = ORIGINAL_LOGIN();
END
GO

GRANT EXECUTE ON usp_GetCurrentEmployee TO AdministrationRole, AdvisorRole, TraineeRole;
GO

-- Ændring: DepartmentId tilføjet til resultatet
ALTER PROCEDURE usp_GetCurrentEmployee
AS
BEGIN
SET NOCOUNT ON;
SELECT EmployeeId, EmployeeFirstName,EmployeeLastName, EmployeeEmail, EmployeePhoneNumber, Position, UserName, DepartmentId
FROM Employee
WHERE UserName = ORIGINAL_LOGIN();
END
GO
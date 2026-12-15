USE SparekassenDB;
GO

CREATE PROCEDURE usp_SearchCustomers
@SearchText NVARCHAR(200)
AS
BEGIN
SET NOCOUNT ON;
IF @SearchText IS NULL OR LTRIM(RTRIM(@SearchText)) = ''
RETURN;

SELECT CustomerId, CustomerFirstName, CustomerLastName, CustomerEmail, CustomerStatus, SSN, CustomerPhoneNumber, CustomerAddress, CustomerZipCode,CustomerCity, CustomerType
FROM Customer
WHERE SSN LIKE '%' + @SearchText + '%'
OR CustomerPhoneNumber LIKE '%' + @SearchText + '%'
OR CustomerFirstName LIKE '%' + @SearchText + '%'
OR CustomerLastName LIKE '%' + @SearchText + '%'
OR (CustomerFirstName + ' ' + CustomerLastName) LIKE '%' + @SearchText + '%'
ORDER BY CustomerFirstName, CustomerLastName DESC;
END 
GO

GRANT EXECUTE ON usp_SearchCustomers TO AdministrationRole, AdvisorRole;
GO

-- Tilføjet: proceduren skal også returnere EmployeeId (kundens rådgiver) og RegistrationDate, som programmet har brug for i kundeoverblikket.
-- (Sorteringen er samtidig rettet til efternavn, fornavn.)
GO
ALTER PROCEDURE usp_SearchCustomers
@SearchText NVARCHAR(200)
AS
BEGIN
SET NOCOUNT ON;
IF @SearchText IS NULL OR LTRIM(RTRIM(@SearchText)) = ''
RETURN;

SELECT CustomerId, EmployeeId, CustomerFirstName, CustomerLastName, CustomerEmail, CustomerStatus, SSN, CustomerPhoneNumber, CustomerAddress, CustomerZipCode, CustomerCity, CustomerType, RegistrationDate
FROM Customer
WHERE  SSN LIKE '%' + @SearchText + '%'
OR CustomerPhoneNumber LIKE '%' + @SearchText + '%'
OR CustomerFirstName LIKE '%' + @SearchText + '%'
OR CustomerLastName LIKE '%' + @SearchText + '%'
OR (CustomerFirstName + ' ' + CustomerLastName) LIKE '%' + @SearchText + '%'
ORDER BY CustomerLastName, CustomerFirstName;
END
GO
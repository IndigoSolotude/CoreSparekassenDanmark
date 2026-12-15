-- Formål: Kundesøgning til praktikanten. Praktikanten har ikke adgang til tabellen Customer, så proceduren læser fra viewet vw_CustomerBasic. Der søges kun på navn (ikke SSN og telefon), og kun grundoplysninger returneres. Det følger princippet om dataminimering (GDPR)
USE SparekassenDB;
GO

CREATE PROCEDURE usp_SearchCustomersBasic
@SearchText NVARCHAR(200)
AS
BEGIN
SET NOCOUNT ON;

-- Ingen søgetekst giver ingen resultater (dataminimering)
IF @SearchText IS NULL OR LTRIM(RTRIM(@SearchText)) = ''
RETURN;

SELECT CustomerId, CustomerFirstName, CustomerLastName, CustomerStatus, CustomerType, RegistrationDate
FROM vw_CustomerBasic
WHERE CustomerFirstName LIKE '%' + @SearchText + '%'
OR CustomerLastName LIKE '%' + @SearchText + '%'
OR (CustomerFirstName + ' ' + CustomerLastName) LIKE '%' + @SearchText + '%'
ORDER BY CustomerLastName, CustomerFirstName;
END 
GO

GRANT EXECUTE ON usp_SearchCustomersBasic TO TraineeRole;
GO

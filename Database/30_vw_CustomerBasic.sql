USE SparekassenDB;
GO

CREATE VIEW vw_CustomerBasic
AS
SELECT CustomerId, CustomerFirstName, CustomerLastName, CustomerStatus
FROM Customer;
GO

GRANT SELECT ON vw_CustomerBasic TO TraineeRole;
GO
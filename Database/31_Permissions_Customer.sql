USE SparekassenDB;
GO

--Læse kundedata
GRANT SELECT ON Customer TO AdministrationRole, AdvisorRole;
GRANT SELECT ON Account TO AdministrationRole, AdvisorRole;
GRANT SELECT ON [Case] TO AdministrationRole, AdvisorRole;
GO

--Rådighedsbeløb: læse, oprette og rette
GRANT SELECT, INSERT, UPDATE ON AvailableAmount TO AdministrationRole, AdvisorRole;
GO
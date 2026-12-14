/*
FORMÅL
Kun administrationen må læse loggen og ingen må ændre i den direkte. Triggers 
kan stadig skrive i den fordi de er ejet af dbo (ownership chaining) 

BEMÆRK
- DENY gælder ikke sysadmin og db_owner, så egen Windows-konto kan stadig ændre i loggen.
*/

USE SparekassenDB;
GO

GRANT SELECT ON AuditLog TO AdministrationRole;
GO

DENY INSERT, UPDATE, DELETE ON AuditLog TO AdministrationRole, AdvisorRole, TraineeRole;
GO
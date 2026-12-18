USE SparekassenDB;
GO

--Sager
GRANT SELECT, INSERT, UPDATE ON [Case] TO AdministrationRole, AdvisorRole;
GRANT DELETE ON [Case] TO AdministrationRole;

--Møder 
GRANT SELECT, INSERT, UPDATE, DELETE ON Meeting TO AdministrationRole, AdvisorRole;

GRANT SELECT, INSERT, DELETE ON MeetingCustomer TO AdministrationRole, AdvisorRole;
GRANT SELECT, INSERT, DELETE ON MeetingEmployee  TO AdministrationRole, AdvisorRole;
GO



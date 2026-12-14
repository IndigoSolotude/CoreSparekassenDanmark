USE SparekassenDB;
GO

--News og Document
GRANT SELECT ON News TO AdministrationRole, AdvisorRole, TraineeRole;
GRANT INSERT ON News TO AdministrationRole, AdvisorRole;
GRANT UPDATE ON News TO AdministrationRole, AdvisorRole;
GRANT DELETE ON News TO AdministrationRole; 
GO

GRANT SELECT ON Document TO AdministrationRole, AdvisorRole, TraineeRole;
GRANT INSERT ON Document TO AdministrationRole, AdvisorRole;
GRANT UPDATE ON Document TO AdministrationRole, AdvisorRole;
GRANT DELETE ON Document TO AdministrationRole; 
GO

GRANT SELECT ON NewsEmployee TO AdministrationRole, AdvisorRole, TraineeRole;
GRANT INSERT ON NewsEmployee TO AdministrationRole, AdvisorRole;
GRANT DELETE ON NewsEmployee TO AdministrationRole; 
GO

GRANT SELECT ON DocumentEmployee TO AdministrationRole, AdvisorRole, TraineeRole;
GRANT INSERT ON DocumentEmployee TO AdministrationRole, AdvisorRole;
GRANT DELETE ON DocumentEmployee TO AdministrationRole; 
GO

GRANT SELECT ON NewsCategory TO AdministrationRole, AdvisorRole, TraineeRole;
GRANT SELECT ON InformationLibrary TO AdministrationRole, AdvisorRole, TraineeRole;
GO

GRANT INSERT ON News TO TraineeRole;
GRANT INSERT ON NewsEmployee TO TraineeRole;
GRANT INSERT ON Document TO TraineeRole;
GRANT INSERT ON DocumentEmployee TO TraineeRole;
-- TESTBRUGERE: fiktive koder, kun til eksamensprojektet.
-- Kører på serveren (master) og i SparekassenDB. Kræver sysadmin.
-- Kør efter 18_Roles.sql.


-- ============ DEL 1: LOGINS (serveren) ============
USE master;
GO

--Lars Mikkelsen (Administration)
CREATE LOGIN lm WITH PASSWORD = 'Min_Kode123', CHECK_POLICY = ON;
--Stefan Nielsen (Advisor)
CREATE LOGIN sn WITH PASSWORD = 'Min_Kode456', CHECK_POLICY = ON;
--Diana Voyens (Trainee)
CREATE LOGIN dv WITH PASSWORD = 'Min_Kode789', CHECK_POLICY = ON;
GO

-- ============ DEL 2: USERS (databasen) ============
USE SparekassenDB;
GO

CREATE USER lm FOR LOGIN lm;
CREATE USER sn FOR LOGIN sn;
CREATE USER dv FOR LOGIN dv;
GO

-- ============ DEL 3: ROLLER ============
ALTER ROLE AdministrationRole ADD MEMBER lm; 
ALTER ROLE AdvisorRole ADD MEMBER sn;
ALTER ROLE TraineeRole ADD MEMBER dv;
GO
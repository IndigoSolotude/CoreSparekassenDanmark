USE SparekassenDB;
GO

-- Rådgiver og administration må rette i eksisterende kunder og konti
-- (Balance er stadig spærret af DENY UPDATE (Balance) i script 36)
GRANT UPDATE ON Customer TO AdministrationRole, AdvisorRole;
GRANT UPDATE ON Account TO AdministrationRole, AdvisorRole;
GO

-- Rådgiveren må også slette nyheder og dokumenter (inkl. mellemtabellerne)
GRANT DELETE ON News TO AdvisorRole;
GRANT DELETE ON NewsEmployee TO AdvisorRole;
GRANT DELETE ON Document TO AdvisorRole;
GRANT DELETE ON DocumentEmployee TO AdvisorRole;
GO

-- Faste overførsler oprettes kun via proceduren, så direkte INSERT fjernes
REVOKE INSERT ON FixedTransfer FROM AdministrationRole, AdvisorRole;
GO
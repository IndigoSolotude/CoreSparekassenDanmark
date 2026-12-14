/*
FORMÅL
Sporbarhed: hver gang en række oprettes, ændres eller slettes i en af bankens
vigtigste tabeller, skriver databasen automatisk en linje i AuditLog.

HVORDAN DET VIRKER
- En trigger er kode, som SQL Server selv kører, når der sker en INSERT, UPDATE
  eller DELETE i tabellen. Den kan ikke springes over, og brugeren behøver ikke
  gøre noget.
- I en trigger findes to midlertidige tabeller: inserted (de nye rækker) og
  deleted (de gamle eller slettede rækker). Ud fra dem afgør triggeren, hvad der
  skete:
    INSERT: rækken findes i inserted, men ikke i deleted
    UPDATE: rækken findes i begge
    DELETE: rækken findes i deleted, men ikke i inserted
- En trigger kører én gang pr. sætning, ikke pr. række. Derfor bruges
  INSERT ... SELECT, så alle berørte rækker logges på én gang.
- AuditLog gemmer tabelnavn, handling og rækkens id. Hvem og hvornår sættes af
  DEFAULT i AuditLog (ORIGINAL_LOGIN() og SYSDATETIME()), så loggen viser det
  login, der foretog ændringen, f.eks. lm eller sn. Loginnavnet svarer til
  Employee.UserName.
- Brugerne har ingen rettigheder på AuditLog. Triggeren skriver i den, fordi
  tabellerne og AuditLog har samme ejer (ownership chaining), så loggen kan ikke
  ændres af medarbejderne.

BEMÆRK
- AuditLog gemmer ikke selve indholdet af rækkerne (f.eks. en slettet sags
  tekst), kun at noget skete, hvor og af hvem. Det er et bevidst valg for at
  undgå, at personoplysninger (f.eks. CPR) havner i loggen.
*/

USE SparekassenDB;
GO

CREATE TRIGGER trg_Case_Audit ON [Case]
AFTER INSERT, UPDATE, DELETE 
AS
BEGIN
SET NOCOUNT ON;

--INSTERT
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'Case', 'INSERT', i.CaseId
FROM inserted i
WHERE NOT EXISTS (SELECT 1 FROM deleted d WHERE d.CaseId = i.CaseId);

--UPDATE
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'Case', 'UPDATE', i.CaseId
FROM inserted i
WHERE EXISTS (SELECT 1 FROM deleted d WHERE d.CaseId = i.CaseId);

--DELETE 
INSERT INTO AuditLog(AuditLogTableName, AuditLogAction, AuditLogRecordId)
SELECT 'Case', 'DELETE', d.CaseId
FROM deleted d
WHERE NOT EXISTS (SELECT 1 FROM inserted i WHERE i.CaseId = d.CaseId);
END
GO  
/*
FORMÅL
Sikre at penge kun kan flyttes gennem proceduren usp_CreateTransaction.
Medarbejdere må ikke ændre saldi eller transaktioner direkte i tabellerne, og
bankdata må ikke slettes.

HVORDAN DET VIRKER
- DENY vinder altid over GRANT. Selv hvis en rolle senere får en rettighed, som
  ville åbne for direkte ændringer, er DENY stadig gældende. Den kan kun
  fjernes med REVOKE.
- Ownership chaining: tabellerne og proceduren har samme ejer (dbo). Når en bruger
  kalder en procedure, tjekker SQL Server kun, om brugeren må køre proceduren
  (EXECUTE). Selve ændringerne i tabellerne udføres af proceduren, ikke af
  brugeren, så DENY på tabellerne stopper ikke proceduren. DENY stopper stadig
  alle direkte forsøg, hvor brugeren selv skriver UPDATE eller INSERT.
- Alle regler (saldo, kontostatus, beløb) ligger i proceduren, og der er ingen
  vej uden om den.

BEMÆRK
- sysadmin og db_owner springer alle rettighedstjek over. Ingen medarbejder må
  være medlem af dem.
- DENY gælder de tre eksisterende roller. En ny rolle skal have samme DENY.
*/

USE SparekassenDB;
GO

--Læse transactioner
GRANT SELECT ON [Transaction] TO AdministrationRole, AdvisorRole;

--Kun usp_CreateTransaction må skrive i [Transaction]
DENY INSERT, UPDATE, DELETE ON [Transaction] TO AdministrationRole, AdvisorRole, TraineeRole;

--Saldoen må ikke ændres direkte 
DENY UPDATE (Balance) ON Account TO AdministrationRole, AdvisorRole, TraineeRole;

--Bankdata slettes ikke
DENY DELETE ON Customer TO AdministrationRole, AdvisorRole, TraineeRole;
DENY DELETE ON Account TO AdministrationRole, AdvisorRole, TraineeRole;
DENY DELETE ON FixedTransfer TO AdministrationRole, AdvisorRole, TraineeRole;
GO
USE SparekassenDB;
GO

CREATE PROCEDURE usp_CreateTransaction
@DebitAccountId INT,
@CreditAccountId INT,
@Amount DECIMAL(38,2),
@TransactionType NVARCHAR(50),
@Reference NVARCHAR(250) = NULL
AS
BEGIN
SET NOCOUNT ON;
SET XACT_ABORT ON; --får SQL Server til at rulle transaktionen tilbage, hvis noget uventet går galt

--1. Tjek input før transaction starter
IF @Amount <= 0 THROW 50004, 'Beløbet skal være større end 0', 1;
IF @DebitAccountId = @CreditAccountId THROW 50003, 'Kontierne må ikke være de samme', 1;

--Finder EmployeeId for den employee der laver transactionen
DECLARE @EmployeeId INT;
SELECT @EmployeeId = EmployeeId FROM Employee WHERE UserName = ORIGINAL_LOGIN();

BEGIN TRY
BEGIN TRANSACTION;

--2. Læs og lås afsenderkontoen - UPDLOCK låser afsenderens konto, mens vi tjekker saldoen. Uden den kunne to overførsler samtidig begge se 500 kr. og begge trække 400.
DECLARE @Balance DECIMAL(38,2), @Status NVARCHAR(50);
SELECT @Balance = Balance, @Status = AccountStatus
FROM Account WITH (UPDLOCK)
WHERE AccountId = @DebitAccountId;

--3. Tjek kontierne og saldoen 
--Tjekker om afsenderkontoen er lukket eller blokeret:
IF @Status IS NULL OR @Status <> 'Open' THROW 50002, 'Afsenderkontoen findes ikke eller er ikke åben', 1;
--Leder efter en række, hvor kontoen har modtagerens id og status Open og hvis den ikke findes:
IF NOT EXISTS (SELECT 1 FROM Account WHERE AccountId = @CreditAccountId AND AccountStatus ='Open') THROW 50002, 'Modtagerkontoen findes ikke eller er ikke åben', 1;
IF @Balance < @Amount THROW 50001, 'Der er ikke nok penge på kontoen', 1;

--4. Flyt pengene
UPDATE Account SET Balance = Balance - @Amount WHERE AccountId = @DebitAccountId;
UPDATE Account SET Balance = Balance + @Amount WHERE AccountId = @CreditAccountId;

--5. Gem transactionen 
INSERT INTO [Transaction] (EmployeeId, TransactionDebitAccountId, TransactionCreditAccountId, TransactionType, TransactionDate, TransactionAmount, TransactionReference)
VALUES (@EmployeeId, @DebitAccountId, @CreditAccountId, @TransactionType, SYSDATETIME(), @Amount, @Reference);

COMMIT TRANSACTION;
END TRY 
BEGIN CATCH 
IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
THROW;
END CATCH 
END 
GO	

--Giver rettigheder til at bruge usp_CreateTransaction
GRANT EXECUTE ON usp_CreateTransaction TO AdministrationRole, AdvisorRole;
GO
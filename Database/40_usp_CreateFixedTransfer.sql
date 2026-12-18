USE SparekassenDB;
GO

CREATE PROCEDURE usp_CreateFixedTransfer
@DebitAccountId INT, 
@CreditAccountId INT,
@Amount DECIMAL(38,2),
@Interval NVARCHAR(50),
@StartDate DATETIME2,
@EndDate DATETIME2,
@RecipientName NVARCHAR(200),
@Description NVARCHAR(MAX) = NULL
AS
BEGIN
SET NOCOUNT ON;

--Beløb skal være positivt
IF @Amount <= 0 THROW 50004, 'Beløbet skal være større end 0.', 1;

--Afsender og modtager må ikke være den samme
IF @DebitAccountId = @CreditAccountId THROW 50003, 'Kontiene må ikke være de samme.', 1;

--Slutdatoen må ikke ligge FØR startdatoen (lig med er tilladt)
IF @EndDate < @StartDate THROW 50006, 'Slutdatoen må ikke ligge før startdatoen', 1;

--Intervallet skal være en af de tilladte værdier
IF @Interval NOT IN ('Daily', 'Monthly', 'Annually') THROW 50007, 'Intervallet skal være Daily, Monthly eller Annually',1;

--Find medarbejderen 
DECLARE @EmployeeId INT;
SELECT @EmployeeId = EmployeeId
FROM Employee
WHERE UserName = ORIGINAL_LOGIN();

--Begge konti skal findes og være åbne
IF NOT EXISTS (SELECT 1 FROM Account WHERE AccountId = @DebitAccountId AND AccountStatus = 'Open') THROW 50002, 'Afsenderkontoen findes ikke eller er ikke åben', 1;
IF NOT EXISTS (SELECT 1 FROM Account WHERE AccountId = @CreditAccountId AND AccountStatus = 'Open') THROW 50002, 'Modtagerkontoen findes ikke eller er ikke åben', 1;

 --Opret aftalen med status 'Active' (ingen penge flyttes her)
INSERT INTO FixedTransfer (EmployeeId, FixedTransferDebitAccountId, FixedTransferCreditAccountId, FixedTransferAmount, FixedTransferInterval, FixedTransferStartDate, FixedTransferEndDate, FixedTransferRecipientName, FixedTransferDescription, FixedTransferStatus)
    VALUES
        (@EmployeeId, @DebitAccountId, @CreditAccountId, @Amount, @Interval, @StartDate, @EndDate, @RecipientName, @Description, 'Active');
END
GO

GRANT EXECUTE ON usp_CreateFixedTransfer TO AdministrationRole, AdvisorRole;
GO

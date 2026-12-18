USE SparekassenDB;
GO

-- Dummy-transaktioner mellem de åbne konti 1, 2 og 3 (konto 4 er Blocked og bruges ikke).
-- Saldoerne på kontiene justeres med de samme beløb, så Balance passer til transaktionerne.
-- Kør som sysadmin (din Windows-login).

IF EXISTS (SELECT 1 FROM [Transaction])
BEGIN
    PRINT 'Transaction indeholder allerede data. Scriptet er ikke kørt.';
    RETURN;
END;

SET XACT_ABORT ON;
BEGIN TRANSACTION;

INSERT INTO [Transaction]
    (EmployeeId, TransactionDebitAccountId, TransactionCreditAccountId,
     TransactionType, TransactionDate, TransactionAmount, TransactionReference)
VALUES
    (2, 1, 2, 'StandardTransfer', '2026-12-14T10:15:00',  500.00, 'Til opsparing'),
    (2, 3, 1, 'StandardTransfer', '2026-12-14T11:30:00', 2500.00, 'Faktura 1001'),
    (2, 1, 3, 'StandardTransfer', '2026-12-15T09:05:00', 1200.00, 'Betaling af regning'),
    (1, 2, 1, 'StandardTransfer', '2026-12-15T14:20:00',  100.00, 'Hævet fra opsparing'),
    (1, 3, 2, 'StandardTransfer', '2026-12-16T08:45:00',  750.00, 'Børneopsparing'),
    (2, 1, 2, 'StandardTransfer', '2026-12-16T16:10:00',  300.00, NULL);

-- Nettoeffekt på saldoerne: konto 1 +600, konto 2 +1.450, konto 3 -2.050 (summen er 0)
UPDATE Account SET Balance = Balance + 600.00  WHERE AccountId = 1;
UPDATE Account SET Balance = Balance + 1450.00 WHERE AccountId = 2;
UPDATE Account SET Balance = Balance - 2050.00 WHERE AccountId = 3;

COMMIT;
GO

SELECT * FROM [Transaction];
SELECT AccountId, AccountName, Balance FROM Account;
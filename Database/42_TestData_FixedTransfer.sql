USE SparekassenDB;
GO

-- Dummy-data til faste overførsler. Kun aftalerne registreres, de udføres ikke automatisk.
-- Kør som sysadmin (din Windows-login), ikke som lm, da INSERT er fjernet fra rollerne.

IF EXISTS (SELECT 1 FROM FixedTransfer)
BEGIN
    PRINT 'FixedTransfer indeholder allerede data. Scriptet er ikke kørt.';
    RETURN;
END;

INSERT INTO FixedTransfer
    (EmployeeId, FixedTransferDebitAccountId, FixedTransferCreditAccountId,
     FixedTransferAmount, FixedTransferInterval, FixedTransferStartDate,
     FixedTransferEndDate, FixedTransferDescription, FixedTransferStatus,
     FixedTransferRecipientName)
VALUES
    (2, 1, 2, 1000.00, 'Monthly',  '2026-12-20', '2027-12-20', 'Månedlig opsparing',          'Active',    'Bert-Elin Poulsen'),
    (1, 3, 1, 8500.00, 'Monthly',  '2026-12-01', '2027-11-30', 'Leje af lokaler',             'Active',    'Bert-Elin Poulsen'),
    (2, 1, 3,  250.00, 'Annually', '2027-01-01', '2030-01-01', 'Årligt kontingent',           'Paused',    'Eriksens Energi'),
    (2, 2, 1,   50.00, 'Daily',    '2026-12-17', '2026-12-31', 'Test af daglig overførsel',   'Cancelled', 'Bert-Elin Poulsen');
GO

SELECT * FROM FixedTransfer;
USE SparekassenDB;
GO

CREATE TABLE FixedTransfer(
FixedTransferId INT IDENTITY(1,1) NOT NULL,
EmployeeId INT NOT NULL, --FK
FixedTransferDebitAccountId INT NOT NULL, --FK
FixedTransferCreditAccountId INT NOT NULL, --FK
FixedTransferAmount DECIMAL (38,2) NOT NULL, 
FixedTransferInterval NVARCHAR(50) NOT NULL,
FixedTransferStartDate DATETIME2 NOT NULL,
FixedTransferEndDate DATETIME2 NOT NULL,
FixedTransferDescription NVARCHAR(MAX) NULL,
FixedTransferStatus NVARCHAR(50) NOT NULL,
FixedTransferRecipientName NVARCHAR(200) NOT NULL,
CONSTRAINT PK_FixedTransfer PRIMARY KEY (FixedTransferId),
CONSTRAINT FK_FixedTransfer_Employee FOREIGN KEY (EmployeeId)
REFERENCES Employee(EmployeeId),
CONSTRAINT FK_FixedTransfer_FixedTransferDebitAccount FOREIGN KEY (FixedTransferDebitAccountId)
REFERENCES Account(AccountId),
CONSTRAINT FK_FixedTransfer_FixedTransferCreditAccount FOREIGN KEY (FixedTransferCreditAccountId)
REFERENCES Account(AccountId),
CONSTRAINT CK_FixedTransfer_FixedTransferInterval CHECK (FixedTransferInterval IN ('Daily', 'Monthly', 'Annually')),
CONSTRAINT CK_FixedTransfer_FixedTransferStatus CHECK (FixedTransferStatus IN ('Active', 'Paused', 'Cancelled')),
CONSTRAINT CK_FixedTransfer_DifferentAccounts CHECK (FixedTransferDebitAccountId <> FixedTransferCreditAccountId),
CONSTRAINT CK_FixedTransfer_CorrectEndDate CHECK (FixedTransferEndDate >= FixedTransferStartDate)
);
GO
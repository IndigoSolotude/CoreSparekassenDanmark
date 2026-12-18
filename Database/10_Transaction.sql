USE SparekassenDB;
GO

CREATE TABLE [Transaction](
TransactionId INT IDENTITY(1,1) NOT NULL,
EmployeeId INT NOT NULL, --FK
TransactionDebitAccountId INT NOT NULL, --FK
TransactionCreditAccountId INT NOT NULL, --FK
TransactionType NVARCHAR (50) NOT NULL,
TransactionStatus NVARCHAR( 50) NOT NULL,
TransactionDate DATETIME2 NOT NULL, 
TransactionAmount DECIMAL(38,2) NOT NULL,
TransactionReference NVARCHAR(250) NULL,
CONSTRAINT PK_Transaction PRIMARY KEY (TransactionId),
CONSTRAINT FK_Transaction_Employee FOREIGN KEY (EmployeeId)
REFERENCES Employee(EmployeeId),
CONSTRAINT FK_Transaction_TransactionDebitAccount FOREIGN KEY (TransactionDebitAccountId)
REFERENCES Account(AccountId),
CONSTRAINT FK_Transaction_TransactionCreditAccount FOREIGN KEY (TransactionCreditAccountId)
REFERENCES Account(AccountId),
CONSTRAINT CK_Transaction_TransactionType CHECK (TransactionType IN ('InstantTransfer', 'StandardTransfer')),
CONSTRAINT CK_Transaction_TransactionStatus CHECK (TransactionStatus IN ('Pending', 'Processing', 'Completed')),
CONSTRAINT CK_Transaction_TransactionDifferentAccounts CHECK (TransactionDebitAccountId <> TransactionCreditAccountId)
);
GO

ALTER TABLE [Transaction] DROP CONSTRAINT CK_Transaction_TransactionStatus;
ALTER TABLE [Transaction] DROP COLUMN TransactionStatus;
GO
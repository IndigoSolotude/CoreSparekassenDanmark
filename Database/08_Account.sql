USE SparekassenDB;
GO

CREATE TABLE Account(
AccountId INT IDENTITY(1,1) NOT NULL,
CustomerId INT NOT NULL, --FK
AccountNumber NVARCHAR(50) NOT NULL,
RegistrationNumber NVARCHAR(50) NOT NULL,
AccountName NVARCHAR(100) NOT NULL,
Balance DECIMAL(38,2) NOT NULL CONSTRAINT DF_Account_Balance DEFAULT 0,
AccountStatus NVARCHAR(50) NOT NULL,
CONSTRAINT PK_Account PRIMARY KEY (AccountId),
CONSTRAINT FK_Account_Customer FOREIGN KEY (CustomerId)
REFERENCES Customer(CustomerId),
CONSTRAINT UQ_Account_AccountNumber UNIQUE(AccountNumber),
CONSTRAINT CK_Account_AccountStatus CHECK (AccountStatus IN ('Open', 'Closed', 'Blocked'))
);
GO
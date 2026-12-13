USE SparekassenDB;
GO

CREATE TABLE AvailableAmount(
AvailableAmountId INT IDENTITY(1,1) NOT NULL,
CustomerId INT NOT NULL, --FK
Salary DECIMAL (38,2) NOT NULL CONSTRAINT DF_AvailableAmount_Salary DEFAULT 0,
RentalIncome DECIMAL(38,2) NOT NULL CONSTRAINT DF_AvailableAmount_RentalIncome DEFAULT 0,
ChildBenefit DECIMAL (38,2) NOT NULL CONSTRAINT DF_AvailableAmount_ChildBenefit DEFAULT 0,
HousingExpense DECIMAL (38,2) NOT NULL CONSTRAINT DF_AvailableAmount_HousingExpense DEFAULT 0,
LoanAndRepayment DECIMAL (38,2) NOT NULL CONSTRAINT DF_AvailableAmount_LoanAndRepayment DEFAULT 0,
InsuranceAndSubscriptions DECIMAL (38,2) NOT NULL CONSTRAINT DF_AvailableAmount_InsuranceAndSubscriptions DEFAULT 0,
AvailableAmountUpdatedDate DATETIME2 NOT NULL CONSTRAINT DF_AvailableAmount_AvailableAmountUpdatedDate DEFAULT SYSDATETIME(),
CONSTRAINT PK_AvailableAmount PRIMARY KEY (AvailableAmountId),
CONSTRAINT FK_AvailableAmount_Customer FOREIGN KEY (CustomerId)
REFERENCES Customer(CustomerId),
CONSTRAINT UQ_AvailableAmount_CustomerId UNIQUE (CustomerId)
);
GO

--Ændring: Rådighedsbeløb udregnes i databasen
ALTER TABLE AvailableAmount 
ADD AvailableAmountTotal AS (Salary + RentalIncome + ChildBenefit - HousingExpense - LoanAndRepayment - InsuranceAndSubscriptions);
GO
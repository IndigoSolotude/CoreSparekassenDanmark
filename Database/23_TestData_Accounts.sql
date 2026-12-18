USE SparekassenDB;
GO

--1. Account 
INSERT INTO Account (CustomerId, AccountNumber, RegistrationNumber, AccountName, Balance, AccountStatus)
VALUES
(1, '1000000001', '3456', 'Lønkonto', 25000.00, 'Open'),
(1, '1000000002', '3456', 'Opsparing', 50.00, 'Open'),
(2, '2000000001', '3456', 'Erhvervskonto', 120000.00, 'Open'),
(2, '2000000002', '3456', 'Gammel konto', 0.00, 'Blocked');
GO

--2. AvailableAmount (to rækker, Ulla har ingen)
INSERT INTO AvailableAmount (CustomerId, Salary, RentalIncome, ChildBenefit, HousingExpense, LoanAndRepayment, InsuranceAndSubscriptions)
VALUES
(1, 32000.00, 0.00, 1500.00, 9500.00, 3200.00, 1800.00),
(2, 55000.00, 8000.00, 0.00, 14000.00, 6500.00, 3200.00);
GO
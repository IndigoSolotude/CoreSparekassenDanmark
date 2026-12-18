USE SparekassenDB;
GO

INSERT INTO Customer (EmployeeId, CustomerFirstName, CustomerLastName, CustomerEmail, CustomerStatus, SSN, CustomerPhoneNumber, CustomerAddress, CustomerZipCode, CustomerCity, CustomerType)
VALUES
(1, 'Bert-Elin', 'Poulsen', 'Beritelin@@example.dk', 'Active', '230467-8672', '44482953', 'Langgade 27', '3450', 'Blovstrød', 0),
(2, 'Sven', 'Eriksen', 'EriksensEnergi@@example.dk', 'Active', '220379-2153', '23672192', 'Fantasigade 99', '9800', 'Hjørring', 1),
(2, 'Ulla', 'Nørreskov', 'Ullanskov@@example.dk', 'Onboarding', '150592-4410', '31572846', 'Skovvej 12', '8000', 'Aarhus C', 0);
GO


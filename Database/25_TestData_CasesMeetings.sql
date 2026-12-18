USE SparekassenDB;
GO

-- 1. Case (fire sager, forskellige statusser og afdelinger)
INSERT INTO [Case]
    (CustomerId, EmployeeId, CaseName, CaseDescription, CaseNotes, CaseStatus, CaseAssignedDepartment, CaseDueDate)
VALUES
(1, 2, 'Boliglån til nyt hus',
    'Kunden ønsker at låne 1.800.000 kr. til køb af hus i Allerød.',
    'Mangler lønsedler for de seneste tre måneder.', 'Pending', 'Credit', '2027-01-15'),
(2, 2, 'Erhvervslån til maskiner',
    'Kunden ønsker finansiering af nye maskiner til virksomheden.',
    NULL, 'New', 'Credit', '2027-02-01'),
(3, 2, 'Onboarding af ny kunde',
    'Indhentning af legitimation og kundekendskab før oprettelse af konti.',
    NULL, 'New', 'Compliance', NULL),
(1, 2, 'Ændring af adresse',
    'Kunden er flyttet og har fået ny adresse registreret.',
    'Bekræftet via NemID.', 'Completed', 'Administration', NULL);
GO

-- 2. Meeting (to møder)
INSERT INTO Meeting
    (MeetingTitle, MeetingDate, MeetingStartTime, MeetingEndTime, MeetingDescription, MeetingParticipants, MeetingPlatform)
VALUES
('Gennemgang af boliglån', '2026-12-18', '10:00', '11:00',
    'Gennemgang af låneansøgning og dokumentation.',
    'Bert-Elin Poulsen, Stefan Nielsen', 'Teams'),
('Onboarding af Ulla Nørreskov', '2026-12-19', '13:00', '13:45',
    NULL,
    'Ulla Nørreskov, Stefan Nielsen, Diana Voyens', 'Fysisk møde');
GO

-- 3. Koblingstabeller (MeetingId 1 og 2 hvis tabellen var tom)
INSERT INTO MeetingEmployee (MeetingId, EmployeeId)
VALUES (1, 2), (2, 2), (2, 3);
GO

INSERT INTO MeetingCustomer (MeetingId, CustomerId)
VALUES (1, 1), (2, 3);
GO
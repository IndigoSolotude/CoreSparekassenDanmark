USE SparekassenDB;
GO

CREATE TABLE MeetingCustomer(
MeetingId INT NOT NULL,
CustomerId INT NOT NULL,
CONSTRAINT PK_MeetingCustomer PRIMARY KEY (MeetingId, CustomerId),
CONSTRAINT FK_MeetingCustomer_Customer FOREIGN KEY (CustomerId)
REFERENCES Customer(CustomerId),
CONSTRAINT FK_MeetingCustomer_Meeting FOREIGN KEY (MeetingId)
REFERENCES Meeting(MeetingId)
);
GO

ALTER TABLE MeetingCustomer DROP CONSTRAINT FK_MeetingCustomer_Meeting;

ALTER TABLE MeetingCustomer ADD CONSTRAINT FK_MeetingCustomer_Meeting FOREIGN KEY (MeetingId)
REFERENCES Meeting(MeetingId) ON DELETE CASCADE;
GO


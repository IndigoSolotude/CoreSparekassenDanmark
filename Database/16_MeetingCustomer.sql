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
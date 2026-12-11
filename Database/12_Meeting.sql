USE SparekassenDB;
GO

CREATE TABLE Meeting(
MeetingId INT IDENTITY(1,1) NOT NULL,
MeetingTitle NVARCHAR(250) NOT NULL,
MeetingDate DATE NOT NULL,
MeetingStartTime TIME(0) NOT NULL,
MeetingEndTime TIME(0) NOT NULL,
MeetingDescription NVARCHAR(MAX) NULL,
MeetingParticipants NVARCHAR(MAX) NOT NULL,
MeetingPlatform NVARCHAR(100) NOT NULL,
CONSTRAINT PK_Meeting PRIMARY KEY (MeetingId),
CONSTRAINT CK_Meeting_MeetingCorrectEndTime CHECK (MeetingEndTime > MeetingStartTime)
);
GO
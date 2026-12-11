USE SparekassenDB;
GO

CREATE TABLE MeetingEmployee(
MeetingId INT NOT NULL,
EmployeeId INT NOT NULL,
CONSTRAINT PK_MeetingEmployee PRIMARY KEY (MeetingId, EmployeeId),
CONSTRAINT FK_MeetingEmployee_Employee FOREIGN KEY (EmployeeId)
REFERENCES Employee(EmployeeId),
CONSTRAINT FK_MeetingEmployee_Meeting FOREIGN KEY (MeetingId)
REFERENCES Meeting(MeetingId)
);
GO
USE SparekassenDB;
GO

CREATE TABLE NewsEmployee(
NewsId INT NOT NULL,
EmployeeId INT NOT NULL,
CONSTRAINT PK_NewsEmployee PRIMARY KEY (NewsId, EmployeeId),
CONSTRAINT FK_NewsEmployee_Employee FOREIGN KEY (EmployeeId)
REFERENCES Employee(EmployeeId),
CONSTRAINT FK_NewsEmployee_News FOREIGN KEY (NewsId)
REFERENCES News(NewsId)
);
GO

ALTER TABLE NewsEmployee DROP CONSTRAINT FK_NewsEmployee_News;

ALTER TABLE NewsEmployee ADD CONSTRAINT FK_NewsEmployee_News FOREIGN KEY (NewsId)
REFERENCES News(NewsId) ON DELETE CASCADE;
GO
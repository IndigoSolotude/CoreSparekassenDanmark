USE SparekassenDB;
GO

CREATE TABLE NewsCategory(
NewsCategoryId INT IDENTITY(1,1) NOT NULL,
Name NVARCHAR(50) NOT NULL,
CONSTRAINT PK_NewsCategory PRIMARY KEY (NewsCategoryId),
CONSTRAINT UQ_NewsCategory_Name UNIQUE (Name),
CONSTRAINT CK_NewsCategory_Name CHECK(Name IN ('Social', 'Business'))
);
GO


USE SparekassenDB;
GO

CREATE TABLE Document(
DocumentId INT IDENTITY(1,1) NOT NULL,
InformationLibraryId INT NOT NULL, --FK
Title NVARCHAR(200) NOT NULL,
DocumentCategory NVARCHAR(200) NOT NULL,
LegalArea NVARCHAR(200) NOT NULL,
LegalSource NVARCHAR(200) NOT NULL,
LegalReference NVARCHAR(200) NOT NULL,
EffectiveDate DATETIME2 NOT NULL,
DocumentStatus NVARCHAR(50) NOT NULL,
Summary NVARCHAR(MAX) NOT NULL, 
FilePath NVARCHAR(MAX) NOT NULL,
RegistrationDate DATETIME2 NOT NULL CONSTRAINT DF_News_RegistrationDate DEFAULT SYSDATETIME(),
CONSTRAINT PK_Document PRIMARY KEY (DocumentId),
CONSTRAINT FK_Document_InformationLibrary FOREIGN KEY (InformationLibraryId)
REFERENCES InformationLibrary(InformationLibraryId),
CONSTRAINT CK_Document_DocumentStatus CHECK (DocumentStatus IN ('Active', 'Repealed'))
);
GO
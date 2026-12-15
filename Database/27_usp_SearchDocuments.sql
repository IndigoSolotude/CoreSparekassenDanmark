USE SparekassenDB;
GO

CREATE PROCEDURE usp_SearchDocuments
@SearchText NVARCHAR(200) = NULL,
@DocumentCategory NVARCHAR(200) = NULL,
@LegalArea NVARCHAR(200) = NULL,
@LegalSource NVARCHAR(200) = NULL,
@DocumentStatus NVARCHAR(50) = NULL
AS 
BEGIN
SET NOCOUNT ON;
SELECT DocumentId, Title, DocumentCategory, LegalArea, LegalSource, DocumentStatus, EffectiveDate
FROM Document
WHERE (@DocumentCategory IS NULL OR DocumentCategory=@DocumentCategory)
AND (@LegalArea IS NULL OR LegalArea=@LegalArea)
AND (@LegalSource IS NULL OR LegalSource=@LegalSource)
AND (@DocumentStatus IS NULL OR DocumentStatus=@DocumentStatus)
AND (@SearchText IS NULL OR Title LIKE '%' + @SearchText + '%' OR Summary LIKE '%' + @SearchText + '%')
ORDER BY DocumentId DESC;
END
GO

GRANT EXECUTE ON usp_SearchDocuments TO AdministrationRole, AdvisorRole, TraineeRole;
GO


-- Tilføjet: proceduren returnerer nu også InformationLibraryId, LegalReference, Summary, FilePath og RegistrationDate, som programmet har brug for.
ALTER PROCEDURE usp_SearchDocuments
@SearchText NVARCHAR(200) = NULL,
@DocumentCategory NVARCHAR(200) = NULL,
@LegalArea NVARCHAR(200) = NULL,
@LegalSource NVARCHAR(200) = NULL,
@DocumentStatus NVARCHAR(50) = NULL
AS 
BEGIN
SET NOCOUNT ON;
SELECT DocumentId, InformationLibraryId, Title, DocumentCategory, LegalArea, LegalSource, LegalReference, DocumentStatus, EffectiveDate, Summary, FilePath, RegistrationDate
FROM Document
WHERE (@DocumentCategory IS NULL OR DocumentCategory=@DocumentCategory)
AND (@LegalArea IS NULL OR LegalArea=@LegalArea)
AND (@LegalSource IS NULL OR LegalSource=@LegalSource)
AND (@DocumentStatus IS NULL OR DocumentStatus=@DocumentStatus)
AND (@SearchText IS NULL OR Title LIKE '%' + @SearchText + '%' OR Summary LIKE '%' + @SearchText + '%')
ORDER BY DocumentId DESC;
END
GO
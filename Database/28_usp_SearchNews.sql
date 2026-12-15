USE SparekassenDB;
GO

CREATE PROCEDURE usp_SearchNews
@NewsCategoryName NVARCHAR (50) = NULL
AS 
BEGIN
SET NOCOUNT ON;
SELECT n.NewsId, n.Title, n.Content, n.CreatedDate, c.Name AS CategoryName
FROM News n
JOIN NewsCategory c ON c.NewsCategoryId = n.NewsCategoryId
WHERE (@NewsCategoryName IS NULL OR c.Name=@NewsCategoryName)
ORDER BY n.CreatedDate DESC;
END
GO

GRANT EXECUTE ON usp_SearchNews TO AdministrationRole, AdvisorRole, TraineeRole;
GO

-- Tilføjet: proceduren returnerer nu også n.NewsCategoryId.
ALTER PROCEDURE usp_SearchNews
@NewsCategoryName NVARCHAR(50) = NULL
AS
BEGIN
SET NOCOUNT ON;
SELECT n.NewsId, n.Title, n.Content, n.CreatedDate, c.Name AS CategoryName, n.NewsCategoryId
FROM News n
JOIN NewsCategory c ON c.NewsCategoryId = n.NewsCategoryId
WHERE (@NewsCategoryName IS NULL OR c.Name=@NewsCategoryName)
ORDER BY n.CreatedDate DESC;
END
GO

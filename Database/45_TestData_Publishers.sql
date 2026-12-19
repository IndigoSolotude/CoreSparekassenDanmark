USE SparekassenDB;
GO
-- Tilknytter en udgiver til testdokumenter og testnyheder, som blev indsat uden en.
-- Dokument 2, 3 og 4: Stefan Nielsen (EmployeeId 2). Nyhed 1, 2 og 3: Lars Mikkelsen (EmployeeId 1).

INSERT INTO DocumentEmployee (DocumentId, EmployeeId)
SELECT d.DocumentId, 2
FROM Document d
WHERE d.DocumentId IN (2, 3, 4)
  AND NOT EXISTS (SELECT 1 FROM DocumentEmployee de WHERE de.DocumentId = d.DocumentId);

INSERT INTO NewsEmployee (NewsId, EmployeeId)
SELECT n.NewsId, 1
FROM News n
WHERE n.NewsId IN (1, 2, 3)
  AND NOT EXISTS (SELECT 1 FROM NewsEmployee ne WHERE ne.NewsId = n.NewsId);
GO
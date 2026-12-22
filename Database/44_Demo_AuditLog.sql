USE SparekassenDB;
GO
-- Demonstrerer security by design: et dokument oprettes som sn (AdvisorRole), og triggerne skriver til AuditLog med ORIGINAL_LOGIN().

-- Opretter et dokument på samme måde som programmet (AddDocument)
INSERT INTO Document
    (InformationLibraryId, Title, DocumentCategory, LegalArea, LegalSource,
     LegalReference, EffectiveDate, DocumentStatus, Summary, FilePath)
VALUES
    (1, 'Vejledning om kreditvurdering', 'Vejledning', 'Kreditret', 'Finanstilsynet',
     'Kreditpolitik 2026', '2026-12-19', 'Active',
     'Testdokument oprettet som sn til dokumentation af AuditLog.', '');

INSERT INTO DocumentEmployee (DocumentId, EmployeeId)
VALUES (SCOPE_IDENTITY(), 2);   -- 2 = Stefan Nielsen (sn)
GO



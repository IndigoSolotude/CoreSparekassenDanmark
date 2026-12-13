USE SparekassenDB;
GO

-- 1. NewsCategory (de to tilladte navne)
INSERT INTO NewsCategory (Name)
VALUES ('Social'), ('Business');
GO

-- 2. Document (peger på InformationLibrary 1)
INSERT INTO Document
    (InformationLibraryId, Title, DocumentCategory, LegalArea, LegalSource, LegalReference, EffectiveDate, DocumentStatus, Summary, FilePath)
VALUES
(1, 'Kundekendskab og hvidvask', 'Regulation', 'Hvidvask', 'Finanstilsynet', 'Hvidvaskloven § 7', '2026-01-01', 'Active',
    'Krav til kundekendskab og identifikation ved oprettelse af kunder.', 'Documents/hvidvask_kundekendskab.pdf'),
(1, 'Kreditpolitik 2026', 'Guideline', 'Kreditgivning', 'Intern', 'Kreditpolitik 2026', '2026-03-01', 'Active',
    'Retningslinjer for vurdering af kreditværdighed og rådighedsbeløb.', 'Documents/kreditpolitik_2026.pdf'),
(1, 'Gammel vejledning om opbevaring af kundedata', 'Regulation', 'Databeskyttelse', 'Datatilsynet', 'GDPR art. 5', '2018-05-25', 'Repealed',
    'Ældre intern vejledning om opbevaring af kundedata, afløst af ny politik.', 'Documents/gammel_gdpr_vejledning.pdf');
GO

-- 3. News (NewsCategoryId: 1 = Social, 2 = Business)
INSERT INTO News (NewsCategoryId, Title, Content)
VALUES
(1, 'Sommerfest for alle medarbejdere',
    'Sparekassen Danmark inviterer alle medarbejdere til sommerfest fredag den 12. juni. Tilmelding sker via din leder.'),
(2, 'Ny kreditpolitik træder i kraft',
    'Fra 1. marts gælder en opdateret kreditpolitik. Læs retningslinjerne i informationsbiblioteket, før du opretter nye lånesager.'),
(2, 'Nye regler om kundekendskab',
    'Finanstilsynet har skærpet kravene til identifikation af kunder. Alle rådgivere skal gennemgå opdateret vejledning inden månedens udgang.'),
(1, 'Velkommen til nye kolleger',
    'Vi byder velkommen til tre nye medarbejdere i Kredit og Compliance. Kig forbi og sig goddag.');
GO



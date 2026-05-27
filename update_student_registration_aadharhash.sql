-- Script to add aadharhash column to Student_Registration table
-- and populate it with SHA256 hash values of existing aadhar_no
-- Database: Yuva

-- IMPORTANT: Please backup your database before running this script!

-- Step 1: Add the aadharhash column to Student_Registration table
ALTER TABLE Student_Registration
ADD aadharhash VARCHAR(64) NULL;

-- Step 2: Update all existing records with SHA256 hash of aadhar_no
-- This will convert the Aadhar number to a SHA256 hash
UPDATE Student_Registration
SET aadharhash = CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', CAST(aadhar_no AS VARCHAR(12))), 2)
WHERE aadhar_no IS NOT NULL
  AND aadhar_no != 0
  AND (aadhar_no != '' OR aadhar_no IS NOT NULL);

-- Step 3: Create an index on the new aadharhash column for better performance
CREATE INDEX IX_Student_Registration_aadharhash ON Student_Registration(aadharhash);

-- Step 4: Create a trigger to automatically hash new/updated Aadhar numbers
-- This ensures that whenever aadhar_no is inserted or updated,
-- the corresponding aadharhash is automatically calculated
CREATE TRIGGER TR_Student_Registration_AadharHash
ON Student_Registration
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- Update aadharhash for inserted/updated records
    UPDATE sr
    SET aadharhash = CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', CAST(sr.aadhar_no AS VARCHAR(12))), 2)
    FROM Student_Registration sr
    INNER JOIN inserted i ON sr.StudentId = i.StudentId
    WHERE sr.aadhar_no IS NOT NULL
      AND sr.aadhar_no != 0
      AND sr.aadhar_no != ''
      AND (sr.aadharhash IS NULL
           OR sr.aadharhash != CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', CAST(sr.aadhar_no AS VARCHAR(12))), 2));
END;

-- Step 5: Verification queries
-- Check total records
SELECT 'Total Records in Student_Registration' as Info, COUNT(*) as Count
FROM Student_Registration;

-- Check records with aadhar_no
SELECT 'Records with Aadhar Number' as Info, COUNT(*) as Count
FROM Student_Registration
WHERE aadhar_no IS NOT NULL AND aadhar_no != 0 AND aadhar_no != '';

-- Check records with aadharhash
SELECT 'Records with Aadhar Hash' as Info, COUNT(*) as Count
FROM Student_Registration
WHERE aadharhash IS NOT NULL;

-- Sample data verification (first 10 records)
SELECT TOP 10
    StudentId,
    aadhar_no,
    aadharhash,
    LEN(aadharhash) as HashLength
FROM Student_Registration
WHERE aadharhash IS NOT NULL
ORDER BY StudentId;

-- Test hash generation for a sample value (optional)
-- SELECT CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', '123456789012'), 2) as SampleHash;

PRINT 'Script completed successfully!';
PRINT 'Column aadharhash has been added to Student_Registration table';
PRINT 'All existing aadhar_no values have been hashed using SHA256';
PRINT 'A trigger has been created to automatically hash future entries';
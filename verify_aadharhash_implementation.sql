-- Verification script for aadharhash implementation
-- Use this script to verify that the aadharhash column has been properly implemented

-- 1. Check if the aadharhash column exists
SELECT
    COLUMN_NAME,
    DATA_TYPE,
    CHARACTER_MAXIMUM_LENGTH,
    IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Student_Registration'
  AND COLUMN_NAME = 'aadharhash';

-- 2. Check if the index exists
SELECT
    i.name AS IndexName,
    c.name AS ColumnName,
    i.type_desc AS IndexType
FROM sys.indexes i
JOIN sys.index_columns ic ON i.object_id = ic.object_id AND i.index_id = ic.index_id
JOIN sys.columns c ON ic.object_id = c.object_id AND ic.column_id = c.column_id
JOIN sys.tables t ON i.object_id = t.object_id
WHERE t.name = 'Student_Registration'
  AND c.name = 'aadharhash';

-- 3. Check if the trigger exists
SELECT
    name AS TriggerName,
    type_desc AS TriggerType,
    is_disabled AS IsDisabled
FROM sys.triggers
WHERE name = 'TR_Student_Registration_AadharHash';

-- 4. Data verification queries
-- Total count of records
SELECT 'Total Records' AS Category, COUNT(*) AS Count
FROM Student_Registration
UNION ALL
-- Records with aadhar_no
SELECT 'Records with Aadhar No', COUNT(*)
FROM Student_Registration
WHERE aadhar_no IS NOT NULL AND aadhar_no != 0 AND aadhar_no != ''
UNION ALL
-- Records with aadharhash
SELECT 'Records with Aadhar Hash', COUNT(*)
FROM Student_Registration
WHERE aadharhash IS NOT NULL AND aadharhash != ''
UNION ALL
-- Records missing hash (should be 0 after implementation)
SELECT 'Records Missing Hash', COUNT(*)
FROM Student_Registration
WHERE aadhar_no IS NOT NULL AND aadhar_no != 0 AND aadhar_no != ''
  AND (aadharhash IS NULL OR aadharhash = '');

-- 5. Sample data display
SELECT TOP 10
    StudentId,
    aadhar_no,
    aadharhash,
    LEN(aadharhash) AS HashLength,
    CASE
        WHEN LEN(aadharhash) = 64 THEN 'Valid SHA256 Hash'
        ELSE 'Invalid Hash Length'
    END AS HashValidation
FROM Student_Registration
WHERE aadharhash IS NOT NULL
ORDER BY StudentId;

-- 6. Test hash consistency
-- This query checks if the stored hash matches what would be generated now
SELECT
    StudentId,
    aadhar_no,
    aadharhash AS StoredHash,
    CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', CAST(aadhar_no AS VARCHAR(12))), 2) AS GeneratedHash,
    CASE
        WHEN aadharhash = CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', CAST(aadhar_no AS VARCHAR(12))), 2)
        THEN 'Match'
        ELSE 'Mismatch'
    END AS HashComparison
FROM Student_Registration
WHERE aadhar_no IS NOT NULL AND aadhar_no != 0 AND aadhar_no != ''
  AND aadharhash IS NOT NULL AND aadharhash != ''
  AND aadharhash != CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', CAST(aadhar_no AS VARCHAR(12))), 2);

-- 7. Check for duplicate hashes (shouldn't exist if aadhar numbers are unique)
SELECT
    aadharhash,
    COUNT(*) AS DuplicateCount
FROM Student_Registration
WHERE aadharhash IS NOT NULL AND aadharhash != ''
GROUP BY aadharhash
HAVING COUNT(*) > 1;

-- 8. Performance test (optional)
-- Test query performance using the hash vs original aadhar number
-- Note: Replace '123456789012' with an actual aadhar number from your data
/*
DECLARE @TestAadhar VARCHAR(12) = '123456789012';
DECLARE @TestHash VARCHAR(64) = CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', @TestAadhar), 2);

-- Query using original aadhar_no
SELECT COUNT(*) FROM Student_Registration WHERE aadhar_no = @TestAadhar;

-- Query using hash
SELECT COUNT(*) FROM Student_Registration WHERE aadharhash = @TestHash;
*/

-- 9. Test the trigger (if implemented)
-- This is a test case - don't run in production without proper testing
/*
-- Insert a test record to see if trigger works
INSERT INTO Student_Registration (StudentId, aadhar_no, [other required columns])
VALUES ('TEST001', '999999999999', [other values]);

-- Check if hash was automatically generated
SELECT StudentId, aadhar_no, aadharhash
FROM Student_Registration
WHERE StudentId = 'TEST001';

-- Clean up test data
DELETE FROM Student_Registration WHERE StudentId = 'TEST001';
*/

PRINT 'Verification queries completed.';
PRINT 'Review the results to ensure aadharhash implementation is working correctly.';
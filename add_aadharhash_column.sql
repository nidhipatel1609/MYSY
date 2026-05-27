-- Script to add aadharhash column and populate with SHA256 hashed Aadhar values
-- Database: Yuva
-- Table: Student registration table (based on the connection string and field usage)

-- Step 1: Add the aadharhash column to store SHA256 hash values
-- Note: Assuming the main student table is where aadhar_no is stored

-- First, let's check what tables contain aadhar_no field
-- You may need to adjust the table name based on your actual table structure

-- Add aadharhash column to the main student table
-- Replace 'StudentTable' with your actual table name that contains aadhar_no
ALTER TABLE StudentTable
ADD aadharhash VARCHAR(64) NULL;

-- Alternative table names based on the application structure:
-- If the table is named differently, use one of these:

-- ALTER TABLE Student_Registration
-- ADD aadharhash VARCHAR(64) NULL;

-- ALTER TABLE Student_Details
-- ADD aadharhash VARCHAR(64) NULL;

-- ALTER TABLE tbl_student
-- ADD aadharhash VARCHAR(64) NULL;

-- Step 2: Create a function to convert Aadhar numbers to SHA256 hash
-- SQL Server doesn't have built-in SHA256, so we'll use HASHBYTES with SHA2_256

-- Update all existing records with SHA256 hash of aadhar_no
UPDATE StudentTable
SET aadharhash = CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', CAST(aadhar_no AS VARCHAR(12))), 2)
WHERE aadhar_no IS NOT NULL
AND aadhar_no != 0
AND aadhar_no != '';

-- Alternative update statements for different possible table names:

-- UPDATE Student_Registration
-- SET aadharhash = CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', CAST(aadhar_no AS VARCHAR(12))), 2)
-- WHERE aadhar_no IS NOT NULL
-- AND aadhar_no != 0
-- AND aadhar_no != '';

-- UPDATE Student_Details
-- SET aadharhash = CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', CAST(aadhar_no AS VARCHAR(12))), 2)
-- WHERE aadhar_no IS NOT NULL
-- AND aadhar_no != 0
-- AND aadhar_no != '';

-- UPDATE tbl_student
-- SET aadharhash = CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', CAST(aadhar_no AS VARCHAR(12))), 2)
-- WHERE aadhar_no IS NOT NULL
-- AND aadhar_no != 0
-- AND aadhar_no != '';

-- Step 3: Create an index on the new aadharhash column for better performance
CREATE INDEX IX_StudentTable_aadharhash ON StudentTable(aadharhash);

-- Alternative index creation for different table names:
-- CREATE INDEX IX_Student_Registration_aadharhash ON Student_Registration(aadharhash);
-- CREATE INDEX IX_Student_Details_aadharhash ON Student_Details(aadharhash);
-- CREATE INDEX IX_tbl_student_aadharhash ON tbl_student(aadharhash);

-- Step 4: Create a trigger to automatically hash new Aadhar numbers
-- This ensures that whenever a new aadhar_no is inserted or updated,
-- the corresponding aadharhash is automatically calculated

CREATE TRIGGER TR_StudentTable_AadharHash
ON StudentTable
AFTER INSERT, UPDATE
AS
BEGIN
    UPDATE StudentTable
    SET aadharhash = CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', CAST(aadhar_no AS VARCHAR(12))), 2)
    FROM StudentTable s
    INNER JOIN inserted i ON s.StudentId = i.StudentId  -- Adjust the primary key column name
    WHERE s.aadhar_no IS NOT NULL
    AND s.aadhar_no != 0
    AND s.aadhar_no != ''
    AND (s.aadharhash IS NULL OR i.aadhar_no != s.aadhar_no);
END;

-- Step 5: Verification queries to check the results
-- Check how many records have been updated
SELECT COUNT(*) as TotalRecords FROM StudentTable;
SELECT COUNT(*) as RecordsWithAadhar FROM StudentTable WHERE aadhar_no IS NOT NULL AND aadhar_no != 0;
SELECT COUNT(*) as RecordsWithHash FROM StudentTable WHERE aadharhash IS NOT NULL;

-- Sample data verification (first 10 records)
SELECT TOP 10
    aadhar_no,
    aadharhash,
    LEN(aadharhash) as HashLength
FROM StudentTable
WHERE aadharhash IS NOT NULL
ORDER BY StudentId;

-- Note:
-- 1. Please replace 'StudentTable' with your actual table name
-- 2. Adjust the primary key column name in the trigger (currently using 'StudentId')
-- 3. Make sure to backup your database before running these scripts
-- 4. Test on a development environment first
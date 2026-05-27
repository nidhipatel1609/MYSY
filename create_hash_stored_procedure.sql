-- Stored Procedure to hash Aadhar numbers
-- This provides an alternative approach to hash Aadhar numbers programmatically

-- Create a stored procedure to generate SHA256 hash for a given Aadhar number
CREATE PROCEDURE sp_GenerateAadharHash
    @AadharNo VARCHAR(12),
    @AadharHash VARCHAR(64) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    -- Generate SHA256 hash
    IF @AadharNo IS NOT NULL AND @AadharNo != '' AND @AadharNo != '0'
    BEGIN
        SET @AadharHash = CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', @AadharNo), 2);
    END
    ELSE
    BEGIN
        SET @AadharHash = NULL;
    END
END;

-- Create a stored procedure to update hash for a specific student
CREATE PROCEDURE sp_UpdateStudentAadharHash
    @StudentId VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @AadharNo VARCHAR(12);
    DECLARE @AadharHash VARCHAR(64);

    -- Get the aadhar_no for the student
    SELECT @AadharNo = CAST(aadhar_no AS VARCHAR(12))
    FROM Student_Registration
    WHERE StudentId = @StudentId;

    -- Generate hash
    IF @AadharNo IS NOT NULL AND @AadharNo != '' AND @AadharNo != '0'
    BEGIN
        SET @AadharHash = CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', @AadharNo), 2);

        -- Update the record
        UPDATE Student_Registration
        SET aadharhash = @AadharHash
        WHERE StudentId = @StudentId;

        PRINT 'Hash updated for Student ID: ' + @StudentId;
    END
    ELSE
    BEGIN
        PRINT 'No valid Aadhar number found for Student ID: ' + @StudentId;
    END
END;

-- Create a stored procedure to batch update all student hashes
CREATE PROCEDURE sp_UpdateAllStudentAadharHashes
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @UpdatedCount INT = 0;

    UPDATE Student_Registration
    SET aadharhash = CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', CAST(aadhar_no AS VARCHAR(12))), 2)
    WHERE aadhar_no IS NOT NULL
      AND aadhar_no != 0
      AND aadhar_no != ''
      AND (aadharhash IS NULL OR aadharhash = '');

    SET @UpdatedCount = @@ROWCOUNT;

    PRINT 'Updated ' + CAST(@UpdatedCount AS VARCHAR(10)) + ' records with Aadhar hash values.';
END;

-- Example usage:
-- DECLARE @Hash VARCHAR(64);
-- EXEC sp_GenerateAadharHash '123456789012', @Hash OUTPUT;
-- SELECT @Hash as GeneratedHash;

-- EXEC sp_UpdateStudentAadharHash 'STUDENT123';

-- EXEC sp_UpdateAllStudentAadharHashes;
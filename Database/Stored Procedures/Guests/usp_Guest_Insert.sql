CREATE PROCEDURE [dbo].[usp_Guest_Insert]
    @FirstName     NVARCHAR(50),
    @LastName      NVARCHAR(50),
    @DateOfBirth   DATE,
    @ContactNumber NVARCHAR(20),
    @EmailAddress  NVARCHAR(100),
    @IDType        NVARCHAR(30),
    @IDNumber      NVARCHAR(50),
    @Address       NVARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;

    IF DATEDIFF(YEAR, @DateOfBirth, CAST(GETDATE() AS DATE))
       - CASE WHEN DATEADD(YEAR, DATEDIFF(YEAR, @DateOfBirth, CAST(GETDATE() AS DATE)), @DateOfBirth) > CAST(GETDATE() AS DATE) THEN 1 ELSE 0 END < 18
    BEGIN
        RAISERROR(N'Guest must be at least 18 years old.', 16, 1);
        RETURN;
    END

    IF EXISTS (
        SELECT 1 FROM [dbo].[tblGuests]
        WHERE [IsDeleted] = 0
          AND (
              (LOWER([FirstName]) = LOWER(@FirstName) AND LOWER([LastName]) = LOWER(@LastName) AND [ContactNumber] = @ContactNumber)
              OR (NULLIF(LTRIM(RTRIM(@IDNumber)), N'') IS NOT NULL AND LOWER([IDNumber]) = LOWER(@IDNumber))
              OR (NULLIF(LTRIM(RTRIM(@EmailAddress)), N'') IS NOT NULL AND LOWER([EmailAddress]) = LOWER(@EmailAddress))
          )
    )
    BEGIN
        RAISERROR(N'A matching active guest already exists (duplicate name/contact, email, or ID number).', 16, 1);
        RETURN;
    END

    INSERT INTO [dbo].[tblGuests]
        ([FirstName], [LastName], [DateOfBirth], [ContactNumber], [EmailAddress], [Nationality], [IDType], [IDNumber], [Address], [IsDeleted])
    VALUES
        (@FirstName, @LastName, @DateOfBirth, @ContactNumber, @EmailAddress, N'Filipino', @IDType, @IDNumber, @Address, 0);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS [GuestID];
END
GO

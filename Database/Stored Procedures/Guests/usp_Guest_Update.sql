CREATE PROCEDURE [dbo].[usp_Guest_Update]
    @GuestID       INT,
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

    IF EXISTS (SELECT 1 FROM [dbo].[tblGuests] WHERE [GuestID] = @GuestID AND [IsDeleted] = 1)
    BEGIN
        RAISERROR(N'Soft-deleted guest records cannot be modified.', 16, 1);
        RETURN;
    END

    IF DATEDIFF(YEAR, @DateOfBirth, CAST(GETDATE() AS DATE))
       - CASE WHEN DATEADD(YEAR, DATEDIFF(YEAR, @DateOfBirth, CAST(GETDATE() AS DATE)), @DateOfBirth) > CAST(GETDATE() AS DATE) THEN 1 ELSE 0 END < 18
    BEGIN
        RAISERROR(N'Guest must be at least 18 years old.', 16, 1);
        RETURN;
    END

    IF EXISTS (
        SELECT 1 FROM [dbo].[tblGuests]
        WHERE [GuestID] <> @GuestID
          AND [IsDeleted] = 0
          AND (
              (LOWER([FirstName]) = LOWER(@FirstName) AND LOWER([LastName]) = LOWER(@LastName) AND [ContactNumber] = @ContactNumber)
              OR (NULLIF(LTRIM(RTRIM(@IDNumber)), N'') IS NOT NULL AND LOWER([IDNumber]) = LOWER(@IDNumber))
              OR (NULLIF(LTRIM(RTRIM(@EmailAddress)), N'') IS NOT NULL AND LOWER([EmailAddress]) = LOWER(@EmailAddress))
          )
    )
    BEGIN
        RAISERROR(N'Another active guest already has the same name/contact, email, or ID number.', 16, 1);
        RETURN;
    END

    UPDATE [dbo].[tblGuests]
    SET
        [FirstName] = @FirstName,
        [LastName] = @LastName,
        [DateOfBirth] = @DateOfBirth,
        [ContactNumber] = @ContactNumber,
        [EmailAddress] = @EmailAddress,
        [IDType] = @IDType,
        [IDNumber] = @IDNumber,
        [Address] = @Address
    WHERE [GuestID] = @GuestID;
END
GO

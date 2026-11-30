CREATE PROCEDURE [dbo].[spValidateUserCredentials]
    @Username NVARCHAR(50),
    @Password NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @NormalizedUsername NVARCHAR(50) = LOWER(LTRIM(RTRIM(@Username)));

    SELECT TOP 1
        u.[UserID],
        ISNULL(e.[EmployeeID], u.[UserID]) AS [EmployeeID],
        u.[Username],
        u.[FullName],
        u.[Role]
    FROM [dbo].[tblUsers] u
    LEFT JOIN [dbo].[tblEmployees] e ON LOWER(e.[Username]) = LOWER(u.[Username])
    WHERE LOWER(u.[Username]) = @NormalizedUsername
      AND u.[Password] COLLATE Latin1_General_CS_AS = @Password
      AND u.[AccountStatus] = N'Active';
END
GO

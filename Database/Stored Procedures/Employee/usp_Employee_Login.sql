CREATE PROCEDURE [dbo].[usp_Employee_Login]
    @Username NVARCHAR(50),
    @Password NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT [EmployeeID], [FullName], [Username], [Role]
    FROM [dbo].[tblEmployees]
    WHERE [Username] = @Username
      AND [Password] COLLATE Latin1_General_CS_AS = @Password
      AND [AccountStatus] = 'Active';
END
GO
CREATE PROCEDURE [dbo].[usp_Guest_GetAll]
    @IncludeDeleted BIT = 0,
    @SearchQuery    NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Q NVARCHAR(100) = NULLIF(LTRIM(RTRIM(@SearchQuery)), N'');

    SELECT
        g.[GuestID],
        g.[FirstName],
        g.[LastName],
        g.[DateOfBirth],
        g.[ContactNumber],
        g.[EmailAddress],
        g.[Nationality],
        g.[IDType],
        g.[IDNumber],
        g.[Address],
        g.[GuestPreferences],
        g.[IsDeleted],
        g.[DeletedAt],
        g.[DeletedBy],
        ISNULL(
            STUFF((
                SELECT N', #' + CAST(r.[ReservationID] AS NVARCHAR(10)) + N' (' + r.[Status] + N')'
                FROM [dbo].[tblReservations] r
                WHERE r.[GuestID] = g.[GuestID] AND r.[IsDeleted] = 0
                ORDER BY r.[ReservationID] DESC
                FOR XML PATH(''), TYPE
            ).value('.', 'NVARCHAR(MAX)'), 1, 2, N''),
            N'No stays yet'
        ) AS [ReservationsSummary]
    FROM [dbo].[tblGuests] g
    WHERE (@IncludeDeleted = 1 OR g.[IsDeleted] = 0)
      AND (
          @Q IS NULL
          OR (g.[FirstName] + N' ' + g.[LastName]) LIKE N'%' + @Q + N'%'
          OR g.[ContactNumber] LIKE N'%' + @Q + N'%'
          OR ISNULL(g.[EmailAddress], N'') LIKE N'%' + @Q + N'%'
          OR ISNULL(g.[Address], N'') LIKE N'%' + @Q + N'%'
          OR ISNULL(g.[IDNumber], N'') LIKE N'%' + @Q + N'%'
      )
    ORDER BY g.[GuestID] ASC;
END
GO

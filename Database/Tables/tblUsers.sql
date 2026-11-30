CREATE TABLE [dbo].[tblUsers]
(
    [UserID]        INT            IDENTITY (1, 1) NOT NULL,
    [Username]      NVARCHAR (50)  NOT NULL,
    [Password]      NVARCHAR (50)  NOT NULL,
    [FullName]      NVARCHAR (100) NOT NULL,
    [Role]          NVARCHAR (20)  NOT NULL,
    [AccountStatus] NVARCHAR (10)  NOT NULL CONSTRAINT [DF_tblUsers_AccountStatus] DEFAULT ('Active'),

    CONSTRAINT [PK_tblUsers] PRIMARY KEY CLUSTERED ([UserID] ASC),
    CONSTRAINT [UQ_tblUsers_Username] UNIQUE ([Username]),
    CONSTRAINT [CK_tblUsers_Role] CHECK ([Role] IN ('Admin', 'Front Desk')),
    CONSTRAINT [CK_tblUsers_AccountStatus] CHECK ([AccountStatus] IN ('Active', 'Inactive'))
);
GO

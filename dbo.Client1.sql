CREATE TABLE [dbo].[Client1] (
    [Id_client] INT        IDENTITY (1, 1) NOT NULL,
    [Fio]       NCHAR (30) NULL,
    [Telephone] NCHAR (15) NULL,
    PRIMARY KEY CLUSTERED ([Id_client] ASC)
);


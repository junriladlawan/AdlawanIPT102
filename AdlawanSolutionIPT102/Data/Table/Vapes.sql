CREATE TABLE [dbo].[Vapes]
(
    VapeId INT IDENTITY(1,1) PRIMARY KEY,
    VapeCode NVARCHAR(50) NOT NULL,
    VapeTitle NVARCHAR(100) NOT NULL,
    VapeCredit FLOAT NOT NULL
);
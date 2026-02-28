CREATE PROCEDURE [dbo].[AddNewVape]
	@VapeCode NVARCHAR(50),
    @VapeTitle NVARCHAR(100),
    @VapeCredit FLOAT
AS
BEGIN
    INSERT INTO Vapes (VapeCode, VapeTitle, VapeCredit)
    VALUES (@VapeCode, @VapeTitle, @VapeCredit)
END
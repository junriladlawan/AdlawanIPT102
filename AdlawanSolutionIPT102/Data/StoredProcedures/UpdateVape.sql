CREATE PROCEDURE [dbo].[UpdateVape]
	@VapeId INT,
    @VapeCode NVARCHAR(50),
    @VapeTitle NVARCHAR(100),
    @VapeCredit FLOAT
AS
BEGIN
    UPDATE Vapes
    SET VapeCode = @VapeCode,
        VapeTitle = @VapeTitle,
        VapeCredit = @VapeCredit
    WHERE VapeId = @VapeId
END
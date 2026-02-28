CREATE PROCEDURE [dbo].[DeleteVape]
	@VapeId INT
AS
BEGIN
    DELETE FROM Vapes WHERE VapeId = @VapeId
END
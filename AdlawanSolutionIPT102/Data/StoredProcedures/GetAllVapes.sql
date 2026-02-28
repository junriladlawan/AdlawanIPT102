CREATE PROCEDURE [dbo].[GetAllVapes]
	AS
BEGIN
    SELECT VapeId, VapeCode, VapeTitle, VapeCredit FROM Vapes
END
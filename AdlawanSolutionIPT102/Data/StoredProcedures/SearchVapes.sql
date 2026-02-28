CREATE PROCEDURE [dbo].[SearchVapes]
	@Keyword NVARCHAR(100)
AS
BEGIN
    SELECT VapeId, VapeCode, VapeTitle, VapeCredit
    FROM Vapes
    WHERE VapeCode LIKE '%' + @Keyword + '%'
       OR VapeTitle LIKE '%' + @Keyword + '%'
END
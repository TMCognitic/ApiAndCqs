CREATE PROCEDURE [dbo].[CSP_AjoutCategorie]
	@Nom NVARCHAR(75)
AS
BEGIN
	BEGIN TRY
		IF @Nom IS NULL
			RAISERROR (N'Le nom ne peut pas être null', 16,1);

		IF LEN(TRIM(@Nom)) = 0
			RAISERROR (N'Le nom ne peut pas vide ou rempli d''espace blanc', 16,1);

		INSERT INTO Categorie (Nom) VALUES (@Nom);
		RETURN 0
	END TRY
	BEGIN CATCH
		THROW
		RETURN -1
	END CATCH
END
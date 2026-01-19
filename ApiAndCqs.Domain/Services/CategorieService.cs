using ApiAndCqs.Domain.Commands;
using ApiAndCqs.Domain.Entities;
using ApiAndCqs.Domain.Mappers;
using ApiAndCqs.Domain.Queries;
using ApiAndCqs.Domain.Repositories;
using BStorm.Tools.Database;
using System.Data.Common;
using Tools.Cqs.Results;

namespace ApiAndCqs.Domain.Services
{
    public class CategorieService : ICategorieRepository
    {
        private readonly DbConnection _dbConnection;

        public CategorieService(DbConnection dbConnection)
        {
            _dbConnection = dbConnection;
            _dbConnection.Open();
        }

        public CqsResult<IEnumerable<Categorie>> Execute(GetCategorieQuery query)
        {
            try
            {
                IEnumerable<Categorie> categories = _dbConnection.ExecuteReader("SELECT Id, Nom FROM Categorie;", dr => dr.ToCategorie()).ToList();
                return CqsResult<IEnumerable<Categorie>>.Success(categories);
            }
            catch (Exception ex)
            {
                return ex;
            }
        }

        public CqsResult<Categorie> Execute(GetCategorieByIdQuery query)
        {
            try
            {
                Categorie? categorie = _dbConnection.ExecuteReader("SELECT Id, Nom FROM Categorie WHERE Id = @Id;", dr => dr.ToCategorie(), parameters: query).SingleOrDefault();

                if (categorie is null)
                    return CqsError.Create("Catégorie non trouvée.");

                return CqsResult<Categorie>.Success(categorie);
            }
            catch (Exception ex)
            {
                return ex;
            }
        }

        public CqsResult Execute(CreerCategorieCommand command)
        {
            try
            {
                int rows = _dbConnection.ExecuteNonQuery("CSP_AjoutCategorie", true, command);

                if (rows is 0)
                    return CqsError.Create("Erreur lors de l'insertion");

                return CqsResult.Success();
            }
            catch (Exception ex)
            {
                return ex;
            }
        }        
    }
}

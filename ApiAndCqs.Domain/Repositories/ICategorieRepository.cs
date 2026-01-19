using ApiAndCqs.Domain.Commands;
using ApiAndCqs.Domain.Entities;
using ApiAndCqs.Domain.Queries;
using Tools.Cqs.Commands;
using Tools.Cqs.Queries;

namespace ApiAndCqs.Domain.Repositories
{
    public interface ICategorieRepository :
        IQueryHandler<GetCategorieQuery, IEnumerable<Categorie>>,
        IQueryHandler<GetCategorieByIdQuery, Categorie>,
        ICommandHandler<CreerCategorieCommand>
    {
    }
}

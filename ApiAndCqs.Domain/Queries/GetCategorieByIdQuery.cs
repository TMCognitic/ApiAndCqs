using ApiAndCqs.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using Tools.Cqs.Queries;

namespace ApiAndCqs.Domain.Queries
{
    public class GetCategorieByIdQuery : IQueryDefinition<Categorie>
    {
        public int Id { get; }

        public GetCategorieByIdQuery(int id)
        {
            Id = id;
        }
    }
}

using ApiAndCqs.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace ApiAndCqs.Domain.Mappers
{
    public static class Mappers
    {
        extension(IDataRecord record)
        {
            //public int Exemple
            //{
            //    get { return 42; }
            //}

            internal Categorie ToCategorie()
            {
                return new Categorie((int)record["Id"], (string)record["Nom"]);
            }

            //internal Film ToFilm()
            //{
            //    return new Film();
            //}
        }
    }
}

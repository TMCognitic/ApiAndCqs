using System;
using System.Collections.Generic;
using System.Text;

namespace ApiAndCqs.Domain.Entities
{
    public class Categorie
    {
        public int Id { get; }
        public string Nom { get; }

        internal Categorie(int id, string nom)
        {
            Id = id;
            Nom = nom;
        }
    }
}

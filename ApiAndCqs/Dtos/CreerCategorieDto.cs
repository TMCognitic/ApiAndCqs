using System.ComponentModel.DataAnnotations;

namespace ApiAndCqs.Dtos
{
    public class CreerCategorieDto
    {
        [StringLength(75, MinimumLength = 1)]
        public string Nom { get; }

        public CreerCategorieDto(string nom)
        {
            Nom = nom;
        }
    }
}

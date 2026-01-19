using Tools.Cqs.Commands;

namespace ApiAndCqs.Domain.Commands
{
    public class CreerCategorieCommand : ICommandDefinition
    {
        public string Nom { get; set; }

        public CreerCategorieCommand(string nom)
        {
            Nom = nom;
        }
    }
}

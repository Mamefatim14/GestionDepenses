using System.Collections.Generic;
using GestionDepenses.Models;

namespace GestionDepenses.Persistence
{
    public class DonneesApplication
    {
        public Utilisateur Utilisateur { get; set; } = new Utilisateur();

        public double Budget { get; set; }

        public List<Depense> Depenses { get; set; } = new();
    }
}
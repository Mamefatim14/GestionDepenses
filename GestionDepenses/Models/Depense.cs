using System;
using System.Collections.Generic;
using System.Text;

namespace GestionDepenses.Models
{
    public class Depense
    {
        public double Montant { get; set; }
        public CategorieDepenses Categorie { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; } = "";
    }
}

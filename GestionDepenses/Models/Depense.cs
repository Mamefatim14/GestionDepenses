using System;

namespace GestionDepenses.Models
{
    public class Depense
    {
        private double montant;

        public double Montant
        {
            get { return montant; }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Le montant doit être positif.");
                }

                montant = value;
            }
        }

        public CategorieDepenses Categorie { get; set; }

        public DateOnly Date { get; set; }

        public string Description { get; set; } = "";

        public Depense()
        {
        }

        public Depense(double montant, CategorieDepenses categorie, DateOnly date, string description)
        {
            Montant = montant;
            Categorie = categorie;
            Date = date;
            Description = description;
        }

        public override string ToString()
        {
            return $"Montant: {Montant}, Catégorie: {Categorie}, Date: {Date.ToString("yyyy-MM-dd")}, Description: {Description}";
        }
    }
}
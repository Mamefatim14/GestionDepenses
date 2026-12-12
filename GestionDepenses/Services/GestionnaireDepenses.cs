using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using GestionDepenses.Models;

namespace GestionDepenses.Services
{
    public class GestionnaireDepenses
    {
        public List<Depense> Depenses { get; set; } = new List<Depense>();

        public void AjouterDepense(Depense depense)
        {
            Depenses.Add(depense);
        }

        public void SupprimerDepense(int index)
        {
            if (index >= 0 && index < Depenses.Count)
            {
                Depenses.RemoveAt(index);
            }
        }

        public void ModifierDepense(int index, Depense nouvelleDepense)
        {
            if (index >= 0 && index < Depenses.Count)
            {
                Depenses[index] = nouvelleDepense;
            }
        }

        public void AfficherDepenses()
        {
            Action<Depense> afficher = d =>
                Console.WriteLine($"Montant: {d.Montant}, Catégorie: {d.Categorie}, Date: {d.Date}, Description: {d.Description}");

            foreach (var depense in Depenses)
            {
                afficher(depense);
            }
        }

        public List<Depense> FiltrerDepenses(CategorieDepenses categorie)
        {
            Func<Depense, bool> filtre = d => d.Categorie == categorie;

            var resultat = Depenses
                .Where(filtre)
                .ToList();

            return resultat;
        }

        public List<Depense> RechercherDepenses(string description)
        {
            Predicate<Depense> recherche = d => d.Description.StartsWith(description);

            var resultat = Depenses
                .Where(d => recherche(d))
                .ToList();

            return resultat;
        }

        public double CalculerTotal()
        {
            Func<Depense, double> montant = d => d.Montant;

            return Depenses.Select(montant).Sum();
        }

        public double CalculerMoyenne()
        {
            if (Depenses.Count == 0)
            {
                return 0;
            }

            return Depenses.Select(d => d.Montant).Average();
        }

        public double CalculerMaximum()
        {
            if (Depenses.Count == 0)
            {
                return 0;
            }

            return Depenses.Select(d => d.Montant).Max();
        }

        public int NombreDepenses()
        {
            return Depenses.Count;
        }

        public double CalculerTotalCategorie(CategorieDepenses categorie)
        {
            return Depenses
                .Where(d => d.Categorie == categorie)
                .Select(d => d.Montant)
                .Sum();
        }
    }
}
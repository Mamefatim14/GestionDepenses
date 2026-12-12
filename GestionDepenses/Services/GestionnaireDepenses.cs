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
            foreach (var depense in Depenses)
            {
                Console.WriteLine($"Montant: {depense.Montant}, Catégorie: {depense.Categorie}, Date: {depense.Date}, Description: {depense.Description}");
            }
        }

        public List<Depense> FiltrerDepenses(CategorieDepenses categorie)
        {
            var resultat = Depenses
                .Where(d => d.Categorie == categorie)
                .ToList();

            return resultat;
        }

        public List<Depense> RechercherDepenses(string description)
        {
            var resultat = Depenses
                .Where(d => d.Description.StartsWith(description))
                .ToList();

            return resultat;
        }

        public double CalculerTotal()
        {
            return Depenses.Select(d => d.Montant).Sum();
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

        public List<Depense> FiltrerParPeriode(DateTime debut, DateTime fin)
        {
            var resultat = Depenses
                .Where(d => d.Date >= debut && d.Date <= fin)
                .ToList();

            return resultat;
        }

        public List<Depense> FiltrerParMontant(double minimum, double maximum)
        {
            var resultat = Depenses
                .Where(d => d.Montant >= minimum && d.Montant <= maximum)
                .ToList();

            return resultat;
        }
    }
}
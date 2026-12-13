using System;
using System.Collections.Generic;
using System.Linq;
using GestionDepenses.Models;
using GestionDepenses.Events;

namespace GestionDepenses.Services
{
    public class GestionnaireDepenses
    {
        public List<Depense> Depenses { get; set; } = new List<Depense>();

        public double BudgetMaximum { get; set; } = 2000;

        public event EventHandler<BudgetDepasseEventArgs>? BudgetDepasse;

        public void AjouterDepense(Depense depense)
        {
            Depenses.Add(depense);
            VerifierBudget();
        }

        public void SupprimerDepense(int index)
        {
            if (index >= 0 && index < Depenses.Count)
            {
                Depenses.Remove(Depenses[index]);
            }
        }

        public void ModifierDepense(int index, Depense nouvelleDepense)
        {
            if (index >= 0 && index < Depenses.Count)
            {
                Depenses[index] = nouvelleDepense;
                VerifierBudget();
            }
        }

        public void AfficherDepenses()
        {
            Action<Depense> afficher = depense =>
                Console.WriteLine($"Montant: {depense.Montant}, Catégorie: {depense.Categorie}, Date: {depense.Date}, Description: {depense.Description}");

            foreach (var depense in Depenses)
            {
                afficher(depense);
            }
        }

        public List<Depense> FiltrerDepenses(CategorieDepenses categorie)
        {
            Predicate<Depense> condition = d => d.Categorie == categorie;

            List<Depense> resultat = new List<Depense>();

            foreach (var depense in Depenses)
            {
                if (condition(depense))
                {
                    resultat.Add(depense);
                }
            }

            return resultat;
        }

        public List<Depense> RechercherDepenses(string description)
        {
            List<Depense> resultat = new List<Depense>();

            var recherche = Depenses
                .Where(d => d.Description.StartsWith(description));

            foreach (var depense in recherche)
            {
                resultat.Add(depense);
            }

            return resultat;
        }

        public double CalculerTotal()
        {
            Func<Depense, double> obtenirMontant = d => d.Montant;

            double total = 0;

            foreach (var depense in Depenses)
            {
                total += obtenirMontant(depense);
            }

            return total;
        }

        public double CalculerMoyenne()
        {
            if (Depenses.Count == 0)
            {
                return 0;
            }

            return CalculerTotal() / Depenses.Count;
        }

        public double CalculerMaximum()
        {
            if (Depenses.Count == 0)
            {
                return 0;
            }

            double maximum = Depenses[0].Montant;

            foreach (var depense in Depenses)
            {
                if (depense.Montant > maximum)
                {
                    maximum = depense.Montant;
                }
            }

            return maximum;
        }

        public int NombreDepenses()
        {
            return Depenses.Count;
        }

        public double CalculerTotalCategorie(CategorieDepenses categorie)
        {
            double total = 0;

            var resultat = Depenses
                .Where(d => d.Categorie == categorie);

            foreach (var depense in resultat)
            {
                total += depense.Montant;
            }

            return total;
        }

        public List<Depense> FiltrerParPeriode(DateTime debut, DateTime fin)
        {
            List<Depense> resultat = new List<Depense>();

            var recherche = Depenses
                .Where(d => d.Date >= debut && d.Date <= fin);

            foreach (var depense in recherche)
            {
                resultat.Add(depense);
            }

            return resultat;
        }

        public List<Depense> FiltrerParMontant(double minimum, double maximum)
        {
            List<Depense> resultat = new List<Depense>();

            var recherche = Depenses
                .Where(d => d.Montant >= minimum && d.Montant <= maximum);

            foreach (var depense in recherche)
            {
                resultat.Add(depense);
            }

            return resultat;
        }

        public void VerifierBudget()
        {
            double total = CalculerTotal();

            if (total > BudgetMaximum)
            {
                BudgetDepasse?.Invoke(this,
                    new BudgetDepasseEventArgs(BudgetMaximum, total));
            }
        }
    }
}
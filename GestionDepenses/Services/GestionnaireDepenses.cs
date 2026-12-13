using System;
using System.Collections.Generic;
using System.Linq;
using GestionDepenses.Models;
using GestionDepenses.Events;

namespace GestionDepenses.Services
{
    public class GestionnaireDepenses
    {
        public List<Depense> Depenses { get; private set; } = new List<Depense>();

        private double budgetMaximum = 2000;

        public double BudgetMaximum
        {
            get { return budgetMaximum; }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Le budget doit être positif.");
                }

                budgetMaximum = value;
                VerifierBudget();
            }
        }

        public event EventHandler<BudgetDepasseEventArgs>? BudgetDepasse;

        public void ChargerDepenses(List<Depense> depenses)
        {
            Depenses = depenses ?? new List<Depense>();
        }

        public void AjouterDepense(Depense depense)
        {
            Depenses.Add(depense);
            VerifierBudget();
        }

        public void SupprimerDepense(int index)
        {
            if (index < 0 || index >= Depenses.Count)
            {
                throw new ArgumentException("Index invalide.");
            }

            Depenses.Remove(Depenses[index]);
        }

        public void ModifierDepense(int index, Depense nouvelleDepense)
        {
            if (index < 0 || index >= Depenses.Count)
            {
                throw new ArgumentException("Index invalide.");
            }

            Depenses[index] = nouvelleDepense;
            VerifierBudget();
        }

        public void AfficherDepenses()
        {
            AfficherDepenses(Depenses);
        }

        public void AfficherDepenses(List<Depense> liste)
        {
            if (liste.Count == 0)
            {
                Console.WriteLine("Aucune dépense.");
            }
            else
            {
                Action<Depense> afficher = depense =>
                    Console.WriteLine($"[{Depenses.IndexOf(depense)}] {depense}");

                liste.ForEach(afficher);
            }
        }

        public List<Depense> Filtrer(Func<Depense, bool> critere)
        {
            return Depenses
                .Where(critere)
                .OrderBy(d => d.Date)
                .ToList();
        }

        public List<Depense> FiltrerDepenses(CategorieDepenses categorie)
        {
            Predicate<Depense> condition = d => d.Categorie == categorie;

            return Depenses
                .Where(d => condition(d))
                .ToList();
        }

        public List<Depense> RechercherDepenses(string description)
        {
            return Filtrer(d => d.Description.ToUpper().StartsWith(description.ToUpper()));
        }

        public List<Depense> FiltrerParPeriode(DateOnly debut, DateOnly fin)
        {
            return Filtrer(d => d.Date >= debut && d.Date <= fin);
        }

        public List<Depense> FiltrerParMontant(double minimum, double maximum)
        {
            return Filtrer(d => d.Montant >= minimum && d.Montant <= maximum);
        }

        public double CalculerTotal()
        {
            Func<Depense, double> obtenirMontant = d => d.Montant;

            return Depenses.Sum(obtenirMontant);
        }

        public double CalculerMoyenne()
        {
            if (Depenses.Count == 0)
            {
                return 0;
            }

            return Depenses.Average(d => d.Montant);
        }

        public double CalculerMaximum()
        {
            if (Depenses.Count == 0)
            {
                return 0;
            }

            return Depenses.Max(d => d.Montant);
        }

        public int NombreDepenses()
        {
            return Depenses.Count;
        }

        public double CalculerTotalCategorie(CategorieDepenses categorie)
        {
            return Depenses
                .Where(d => d.Categorie == categorie)
                .Sum(d => d.Montant);
        }

        public Dictionary<CategorieDepenses, double> RepartitionParCategorie()
        {
            Dictionary<CategorieDepenses, double> repartition = new Dictionary<CategorieDepenses, double>();

            List<CategorieDepenses> categories = new List<CategorieDepenses>
            {
                CategorieDepenses.Alimentation,
                CategorieDepenses.Logement,
                CategorieDepenses.Transport,
                CategorieDepenses.Loisirs,
                CategorieDepenses.Autre
            };

            categories.ForEach(categorie => repartition.Add(categorie, CalculerTotalCategorie(categorie)));

            return repartition;
        }

        public void AfficherRapport(Utilisateur utilisateur)
        {
            Console.WriteLine("=========================================");
            Console.WriteLine("Rapport général des dépenses");
            Console.WriteLine("=========================================");
            Console.WriteLine($"Utilisateur : {utilisateur.Prenom} {utilisateur.Nom}");
            Console.WriteLine($"Budget maximum : {BudgetMaximum} $");
            Console.WriteLine($"Nombre de dépenses : {NombreDepenses()}");
            Console.WriteLine($"Total des dépenses : {CalculerTotal()} $");
            Console.WriteLine($"Moyenne des dépenses : {CalculerMoyenne()} $");
            Console.WriteLine($"Dépense maximale : {CalculerMaximum()} $");
            Console.WriteLine("Répartition par catégorie :");

            foreach (var ligne in RepartitionParCategorie())
            {
                Console.WriteLine($"{ligne.Key} : {ligne.Value} $");
            }

            Console.WriteLine($"Budget restant : {BudgetMaximum - CalculerTotal()} $");
            Console.WriteLine("=========================================");
        }

        private void VerifierBudget()
        {
            double total = CalculerTotal();

            if (total > BudgetMaximum)
            {
                BudgetDepasse?.Invoke(this, new BudgetDepasseEventArgs(BudgetMaximum, total));
            }
        }
    }
}
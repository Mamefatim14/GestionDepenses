using System;
using System.IO;
using System.Text.Json;
using GestionDepenses.Models;
using GestionDepenses.Services;
using GestionDepenses.Events;
using GestionDepenses.Persistence;

namespace GestionDepenses
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Utilisateur utilisateur = new Utilisateur();
            utilisateur.Nom = "Dione";
            utilisateur.Prenom = "Fatou";
            utilisateur.Email = "fatou.dione@example.com";

            GestionnaireDepenses gestionnaire = new GestionnaireDepenses();

            gestionnaire.BudgetMaximum = 2000;
            gestionnaire.BudgetDepasse += AfficherAlerteBudget;

            try
            {
                if (File.Exists("depenses.json"))
                {
                    string contenu = File.ReadAllText("depenses.json");

                    DonneesApplication? donneesApplication =
                        JsonSerializer.Deserialize<DonneesApplication>(contenu);

                    if (donneesApplication != null)
                    {
                        utilisateur = donneesApplication.Utilisateur;
                        gestionnaire.BudgetMaximum = donneesApplication.Budget;
                        gestionnaire.Depenses = donneesApplication.Depenses;

                        Console.WriteLine("Données chargées avec succès.");
                    }
                    else
                    {
                        throw new Exception("Données invalides.");
                    }
                }
                else
                {
                    Depense depense1 = new Depense();
                    depense1.Montant = 50.0;
                    depense1.Categorie = CategorieDepenses.Alimentation;
                    depense1.Date = DateTime.Now;
                    depense1.Description = "Achat de nourriture";

                    Depense depense2 = new Depense();
                    depense2.Montant = 100.0;
                    depense2.Categorie = CategorieDepenses.Logement;
                    depense2.Date = DateTime.Now;
                    depense2.Description = "Loyer du mois";

                    gestionnaire.AjouterDepense(depense1);
                    gestionnaire.AjouterDepense(depense2);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"Erreur de chargement : {e.Message}");
                return;
            }

            Console.WriteLine($"Dépenses de {utilisateur.Prenom} {utilisateur.Nom}:");

            gestionnaire.AfficherDepenses();

            int choix = 0;

            do
            {
                Console.WriteLine("1. Ajouter une dépense");
                Console.WriteLine("2. Modifier une dépense");
                Console.WriteLine("3. Supprimer une dépense");
                Console.WriteLine("4. Lister les dépenses");
                Console.WriteLine("5. Filtrer les dépenses");
                Console.WriteLine("6. Rechercher une dépense");
                Console.WriteLine("7. Afficher le rapport général");
                Console.WriteLine("8. Filtrer par période");
                Console.WriteLine("9. Filtrer par montant");
                Console.WriteLine("10. Sauvegarder les données");
                Console.WriteLine("11. Quitter l'application");
                Console.WriteLine("12. Définir le budget maximal");
                Console.Write("Choix : ");

                try
                {
                    choix = int.Parse(Console.ReadLine() ?? "");

                    switch (choix)
                    {
                        case 1:
                            Depense nouvelleDepense = new Depense();

                            Console.Write("Montant : ");
                            nouvelleDepense.Montant = double.Parse(Console.ReadLine() ?? "");

                            if (nouvelleDepense.Montant <= 0)
                            {
                                throw new ArgumentException("Le montant doit être positif.");
                            }

                            Console.Write("Catégorie (0: Alimentation, 1: Logement, 2: Transport, 3: Loisirs, 4: Autre) : ");

                            int categorieAjout = int.Parse(Console.ReadLine() ?? "");

                            if (categorieAjout < 0 || categorieAjout > 4)
                            {
                                throw new ArgumentException("Catégorie invalide.");
                            }

                            nouvelleDepense.Categorie = (CategorieDepenses)categorieAjout;

                            Console.Write("Date de la dépense (AAAA-MM-JJ) : ");
                            nouvelleDepense.Date = DateTime.Parse(Console.ReadLine() ?? "");

                            Console.Write("Description : ");
                            nouvelleDepense.Description = Console.ReadLine() ?? "";

                            gestionnaire.AjouterDepense(nouvelleDepense);
                            break;

                        case 2:
                            Console.Write("Index de la dépense à modifier : ");
                            int indexAModifier = int.Parse(Console.ReadLine() ?? "");

                            if (indexAModifier < 0 || indexAModifier >= gestionnaire.Depenses.Count)
                            {
                                throw new ArgumentException("Index invalide.");
                            }

                            Depense depenseModifiee = new Depense();

                            Console.Write("Nouveau montant : ");
                            depenseModifiee.Montant = double.Parse(Console.ReadLine() ?? "");

                            if (depenseModifiee.Montant <= 0)
                            {
                                throw new ArgumentException("Le montant doit être positif.");
                            }

                            Console.Write("Nouvelle catégorie (0: Alimentation, 1: Logement, 2: Transport, 3: Loisirs, 4: Autre) : ");

                            int categorieModification = int.Parse(Console.ReadLine() ?? "");

                            if (categorieModification < 0 || categorieModification > 4)
                            {
                                throw new ArgumentException("Catégorie invalide.");
                            }

                            depenseModifiee.Categorie = (CategorieDepenses)categorieModification;

                            Console.Write("Nouvelle date (AAAA-MM-JJ) : ");
                            depenseModifiee.Date = DateTime.Parse(Console.ReadLine() ?? "");

                            Console.Write("Nouvelle description : ");
                            depenseModifiee.Description = Console.ReadLine() ?? "";

                            gestionnaire.ModifierDepense(indexAModifier, depenseModifiee);
                            break;

                        case 3:
                            Console.Write("Index de la dépense à supprimer : ");
                            int indexASupprimer = int.Parse(Console.ReadLine() ?? "");

                            if (indexASupprimer < 0 || indexASupprimer >= gestionnaire.Depenses.Count)
                            {
                                throw new ArgumentException("Index invalide.");
                            }

                            gestionnaire.SupprimerDepense(indexASupprimer);
                            break;

                        case 4:
                            gestionnaire.AfficherDepenses();
                            break;

                        case 5:
                            Console.Write("Catégorie (0: Alimentation, 1: Logement, 2: Transport, 3: Loisirs, 4: Autre) : ");

                            int categorieFiltre = int.Parse(Console.ReadLine() ?? "");

                            if (categorieFiltre < 0 || categorieFiltre > 4)
                            {
                                throw new ArgumentException("Catégorie invalide.");
                            }

                            CategorieDepenses categorie = (CategorieDepenses)categorieFiltre;

                            var depensesFiltrees = gestionnaire.FiltrerDepenses(categorie);

                            foreach (var depense in depensesFiltrees)
                            {
                                Console.WriteLine($"Montant: {depense.Montant}, Catégorie: {depense.Categorie}, Date: {depense.Date}, Description: {depense.Description}");
                            }
                            break;

                        case 6:
                            Console.Write("Description à rechercher : ");
                            string description = Console.ReadLine() ?? "";

                            var depensesRecherchees = gestionnaire.RechercherDepenses(description);

                            foreach (var depense in depensesRecherchees)
                            {
                                Console.WriteLine($"Montant: {depense.Montant}, Catégorie: {depense.Categorie}, Date: {depense.Date}, Description: {depense.Description}");
                            }
                            break;

                        case 7:
                            Console.WriteLine("Rapport général des dépenses");
                            Console.WriteLine($"Utilisateur : {utilisateur.Prenom} {utilisateur.Nom}");
                            Console.WriteLine($"Budget maximum : {gestionnaire.BudgetMaximum} $");
                            Console.WriteLine($"Nombre de dépenses : {gestionnaire.NombreDepenses()}");
                            Console.WriteLine($"Total des dépenses : {gestionnaire.CalculerTotal()} $");
                            Console.WriteLine($"Moyenne des dépenses : {gestionnaire.CalculerMoyenne()} $");
                            Console.WriteLine($"Dépense maximale : {gestionnaire.CalculerMaximum()} $");

                            Console.WriteLine("Répartition par catégorie :");

                            Console.WriteLine($"Alimentation : {gestionnaire.CalculerTotalCategorie(CategorieDepenses.Alimentation)} $");
                            Console.WriteLine($"Logement : {gestionnaire.CalculerTotalCategorie(CategorieDepenses.Logement)} $");
                            Console.WriteLine($"Transport : {gestionnaire.CalculerTotalCategorie(CategorieDepenses.Transport)} $");
                            Console.WriteLine($"Loisirs : {gestionnaire.CalculerTotalCategorie(CategorieDepenses.Loisirs)} $");
                            Console.WriteLine($"Autre : {gestionnaire.CalculerTotalCategorie(CategorieDepenses.Autre)} $");

                            Console.WriteLine($"Budget restant : {gestionnaire.BudgetMaximum - gestionnaire.CalculerTotal()} $");
                            break;

                        case 8:
                            Console.Write("Date de début (AAAA-MM-JJ) : ");
                            DateTime debut = DateTime.Parse(Console.ReadLine() ?? "");

                            Console.Write("Date de fin (AAAA-MM-JJ) : ");
                            DateTime fin = DateTime.Parse(Console.ReadLine() ?? "");

                            if (debut.Date > fin.Date)
                            {
                                throw new ArgumentException("La date de début doit précéder la date de fin.");
                            }

                            debut = debut.Date;
                            fin = fin.Date.AddDays(1).AddTicks(-1);

                            var depensesPeriode = gestionnaire.FiltrerParPeriode(debut, fin);

                            foreach (var depense in depensesPeriode)
                            {
                                Console.WriteLine($"Montant: {depense.Montant}, Catégorie: {depense.Categorie}, Date: {depense.Date}, Description: {depense.Description}");
                            }
                            break;

                        case 9:
                            Console.Write("Montant minimum : ");
                            double minimum = double.Parse(Console.ReadLine() ?? "");

                            Console.Write("Montant maximum : ");
                            double maximum = double.Parse(Console.ReadLine() ?? "");

                            if (minimum < 0 || maximum < minimum)
                            {
                                throw new ArgumentException("Intervalle de montants invalide.");
                            }

                            var depensesMontant = gestionnaire.FiltrerParMontant(minimum, maximum);

                            foreach (var depense in depensesMontant)
                            {
                                Console.WriteLine($"Montant: {depense.Montant}, Catégorie: {depense.Categorie}, Date: {depense.Date}, Description: {depense.Description}");
                            }
                            break;

                        case 10:
                            SauvegarderDonnees(utilisateur, gestionnaire);
                            break;

                        case 11:
                            SauvegarderDonnees(utilisateur, gestionnaire);
                            Console.WriteLine("Au revoir !");
                            break;

                        case 12:
                            Console.Write("Nouveau budget maximal : ");
                            double nouveauBudget = double.Parse(Console.ReadLine() ?? "");

                            if (!double.IsFinite(nouveauBudget) || nouveauBudget <= 0)
                            {
                                throw new ArgumentException("Le budget doit être positif et fini.");
                            }

                            gestionnaire.BudgetMaximum = nouveauBudget;

                            Console.WriteLine("Budget modifié avec succès.");

                            gestionnaire.VerifierBudget();
                            break;

                        default:
                            Console.WriteLine("Option invalide.");
                            break;
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Erreur : saisie incorrecte.");
                    choix = 0;
                }
                catch (Exception e)
                {
                    Console.WriteLine($"Erreur : {e.Message}");
                    choix = 0;
                }

            } while (choix != 11);
        }

        static void AfficherAlerteBudget(object? sender, BudgetDepasseEventArgs e)
        {
            Console.WriteLine("Attention ! Budget dépassé !");
            Console.WriteLine($"Budget maximum : {e.BudgetMaximum} $");
            Console.WriteLine($"Total des dépenses : {e.TotalDepenses} $");
            Console.WriteLine($"Dépassement : {e.Depassement} $");
        }

        static void SauvegarderDonnees(Utilisateur utilisateur, GestionnaireDepenses gestionnaire)
        {
            DonneesApplication donneesApplication = new DonneesApplication();

            donneesApplication.Utilisateur = utilisateur;
            donneesApplication.Budget = gestionnaire.BudgetMaximum;
            donneesApplication.Depenses = gestionnaire.Depenses;

            string json = JsonSerializer.Serialize(
                donneesApplication,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                }
            );

            File.WriteAllText("depenses.json", json);

            Console.WriteLine("Données sauvegardées avec succès.");
        }
    }
}
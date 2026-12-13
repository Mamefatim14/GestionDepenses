using System;
using System.IO;
using System.Text.Json;
using GestionDepenses.Models;
using GestionDepenses.Services;
using GestionDepenses.Persistence;

namespace GestionDepenses
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Utilisateur utilisateur = new Utilisateur("Dione", "Fatou", "fatou.dione@example.com");
            GestionnaireDepenses gestionnaire = new GestionnaireDepenses();

            try
            {
                if (File.Exists("depenses.json"))
                {
                    string contenu = File.ReadAllText("depenses.json");

                    DonneesApplication? donneesApplication =
                        JsonSerializer.Deserialize<DonneesApplication>(contenu);

                    if (donneesApplication != null)
                    {
                        utilisateur = donneesApplication.Utilisateur ?? utilisateur;
                        gestionnaire.ChargerDepenses(donneesApplication.Depenses);
                        gestionnaire.BudgetMaximum = donneesApplication.Budget;

                        Console.WriteLine("Données chargées avec succès.");
                    }
                    else
                    {
                        throw new Exception("Données invalides.");
                    }
                }
                else
                {
                    gestionnaire.AjouterDepense(new Depense(50.0, CategorieDepenses.Alimentation, new DateTime(2026, 12, 1), "Achat de nourriture"));
                    gestionnaire.AjouterDepense(new Depense(100.0, CategorieDepenses.Logement, new DateTime(2026, 12, 1), "Loyer du mois"));
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"Erreur de chargement : {e.Message}");

                utilisateur = new Utilisateur("Dione", "Fatou", "fatou.dione@example.com");
                gestionnaire = new GestionnaireDepenses();
            }

            gestionnaire.BudgetDepasse += utilisateur.RecevoirAlerteBudget;

            Console.WriteLine($"Dépenses de {utilisateur.Prenom} {utilisateur.Nom}:");

            gestionnaire.AfficherDepenses();

            int choix = 0;

            do
            {
                Console.WriteLine();
                Console.WriteLine("===== Gestion des dépenses =====");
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
                Console.WriteLine("11. Définir le budget maximal");
                Console.WriteLine("12. Quitter l'application");
                Console.Write("Choix : ");

                try
                {
                    choix = int.Parse(Console.ReadLine() ?? "");

                    switch (choix)
                    {
                        case 1:
                            Console.Write("Montant : ");
                            double montant = double.Parse(Console.ReadLine() ?? "");

                            CategorieDepenses categorieAjout = LireCategorie("Catégorie (0: Alimentation, 1: Logement, 2: Transport, 3: Loisirs, 4: Autre) : ");

                            DateTime date = LireDate("Date de la dépense :");

                            Console.Write("Description : ");
                            string descriptionAjout = Console.ReadLine() ?? "";

                            gestionnaire.AjouterDepense(new Depense(montant, categorieAjout, date, descriptionAjout));
                            break;

                        case 2:
                            gestionnaire.AfficherDepenses();

                            Console.Write("Index de la dépense à modifier : ");
                            int indexAModifier = int.Parse(Console.ReadLine() ?? "");

                            if (indexAModifier < 0 || indexAModifier >= gestionnaire.NombreDepenses())
                            {
                                throw new ArgumentException("Index invalide.");
                            }

                            Console.Write("Nouveau montant : ");
                            double nouveauMontant = double.Parse(Console.ReadLine() ?? "");

                            CategorieDepenses categorieModification = LireCategorie("Nouvelle catégorie (0: Alimentation, 1: Logement, 2: Transport, 3: Loisirs, 4: Autre) : ");

                            DateTime nouvelleDate = LireDate("Nouvelle date :");

                            Console.Write("Nouvelle description : ");
                            string nouvelleDescription = Console.ReadLine() ?? "";

                            gestionnaire.ModifierDepense(indexAModifier, new Depense(nouveauMontant, categorieModification, nouvelleDate, nouvelleDescription));
                            break;

                        case 3:
                            gestionnaire.AfficherDepenses();

                            Console.Write("Index de la dépense à supprimer : ");
                            int indexASupprimer = int.Parse(Console.ReadLine() ?? "");

                            gestionnaire.SupprimerDepense(indexASupprimer);
                            break;

                        case 4:
                            gestionnaire.AfficherDepenses();
                            break;

                        case 5:
                            CategorieDepenses categorie = LireCategorie("Catégorie (0: Alimentation, 1: Logement, 2: Transport, 3: Loisirs, 4: Autre) : ");

                            gestionnaire.AfficherDepenses(gestionnaire.FiltrerDepenses(categorie));
                            break;

                        case 6:
                            Console.Write("Description à rechercher : ");
                            string description = Console.ReadLine() ?? "";

                            gestionnaire.AfficherDepenses(gestionnaire.RechercherDepenses(description));
                            break;

                        case 7:
                            gestionnaire.AfficherRapport(utilisateur);
                            break;

                        case 8:
                            DateTime debut = LireDate("Date de début :");
                            DateTime fin = LireDate("Date de fin :");

                            if (debut > fin)
                            {
                                throw new ArgumentException("La date de début doit précéder la date de fin.");
                            }

                            gestionnaire.AfficherDepenses(gestionnaire.FiltrerParPeriode(debut, fin));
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

                            gestionnaire.AfficherDepenses(gestionnaire.FiltrerParMontant(minimum, maximum));
                            break;

                        case 10:
                            SauvegarderDonnees(utilisateur, gestionnaire);
                            break;

                        case 11:
                            Console.Write("Nouveau budget maximal : ");
                            double nouveauBudget = double.Parse(Console.ReadLine() ?? "");

                            gestionnaire.BudgetMaximum = nouveauBudget;

                            Console.WriteLine("Budget modifié avec succès.");
                            break;

                        case 12:
                            SauvegarderDonnees(utilisateur, gestionnaire);
                            gestionnaire.BudgetDepasse -= utilisateur.RecevoirAlerteBudget;
                            Console.WriteLine("Au revoir !");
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

            } while (choix != 12);
        }

        static CategorieDepenses LireCategorie(string message)
        {
            Console.Write(message);

            int categorie = int.Parse(Console.ReadLine() ?? "");

            if (categorie < 0 || categorie > 4)
            {
                throw new ArgumentException("Catégorie invalide.");
            }

            return (CategorieDepenses)categorie;
        }

        static DateTime LireDate(string message)
        {
            Console.WriteLine(message);

            Console.Write("Année : ");
            int annee = int.Parse(Console.ReadLine() ?? "");

            Console.Write("Mois : ");
            int mois = int.Parse(Console.ReadLine() ?? "");

            Console.Write("Jour : ");
            int jour = int.Parse(Console.ReadLine() ?? "");

            try
            {
                return new DateTime(annee, mois, jour);
            }
            catch (Exception)
            {
                throw new ArgumentException("Date invalide.");
            }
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
using System;
using GestionDepenses.Models;
using GestionDepenses.Services;

namespace GestionDepenses
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Utilisateur utilisateur = new Utilisateur
            {
                Nom = "Dione",
                Prenom = "Fatou",
                Email = "fatou.dione@example.com"
            };

            GestionnaireDepenses gestionnaire = new GestionnaireDepenses();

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

            Console.WriteLine($"Dépenses de {utilisateur.Prenom} {utilisateur.Nom}:");

            gestionnaire.AfficherDepenses();

            int choix;

            do
            {
                Console.WriteLine("1. Ajouter une dépense");
                Console.WriteLine("2. Modifier une dépense");
                Console.WriteLine("3. Supprimer une dépense");
                Console.WriteLine("4. Lister les dépenses");
                Console.WriteLine("5. Quitter l’application");
                Console.Write("Choix : ");

                choix = Convert.ToInt32(Console.ReadLine());

                switch (choix)
                {
                    case 1:
                        Depense nouvelleDepense = new Depense();
                        Console.Write("Montant: ");
                        nouvelleDepense.Montant = Convert.ToDouble(Console.ReadLine());
                        Console.Write("Catégorie (0: Alimentation, 1: Logement, 2: Transport, 3: Loisirs, 4: Autre): ");
                        nouvelleDepense.Categorie = (CategorieDepenses)Convert.ToInt32(Console.ReadLine());
                        Console.Write("Date: ");
                        nouvelleDepense.Date = Convert.ToDateTime(Console.ReadLine());
                        Console.Write("Description: ");
                        nouvelleDepense.Description = Console.ReadLine() ?? "";
                        gestionnaire.AjouterDepense(nouvelleDepense);
                        break;

                    case 2:
                        Console.Write("Index de la dépense à modifier: ");
                        int indexAModifier = Convert.ToInt32(Console.ReadLine());
                        Depense depenseModifiee = new Depense();
                        Console.Write("Nouveau montant: ");
                        depenseModifiee.Montant = Convert.ToDouble(Console.ReadLine());
                        Console.Write("Nouvelle catégorie (0: Alimentation, 1: Logement, 2: Transport, 3: Loisirs, 4: Autre): ");
                        depenseModifiee.Categorie = (CategorieDepenses)Convert.ToInt32(Console.ReadLine());
                        Console.Write("Nouvelle date: ");
                        depenseModifiee.Date = Convert.ToDateTime(Console.ReadLine());
                        Console.Write("Nouvelle description: ");
                        depenseModifiee.Description = Console.ReadLine() ?? "";
                        gestionnaire.ModifierDepense(indexAModifier, depenseModifiee);
                        break;

                    case 3:
                        Console.Write("Index de la dépense à supprimer: ");
                        int indexASupprimer = Convert.ToInt32(Console.ReadLine());
                        gestionnaire.SupprimerDepense(indexASupprimer);
                        break;

                    case 4:
                        gestionnaire.AfficherDepenses();
                        break;

                    case 5:
                        Console.WriteLine("Au revoir!");
                        break;

                    default:
                        Console.WriteLine("Option invalide. Veuillez réessayer.");
                        break;
                }

            } while (choix != 5);
        }
    }
}
using System;
using GestionDepenses.Events;

namespace GestionDepenses.Models
{
    public class Utilisateur
    {
        public string Nom { get; set; } = "";

        public string Prenom { get; set; } = "";

        public string Email { get; set; } = "";

        public Utilisateur()
        {
        }

        public Utilisateur(string nom, string prenom, string email)
        {
            Nom = nom;
            Prenom = prenom;
            Email = email;
        }

        public void RecevoirAlerteBudget(object? sender, BudgetDepasseEventArgs e)
        {
            Console.WriteLine("Attention ! Budget dépassé !");
            Console.WriteLine($"Budget maximum : {e.BudgetMaximum} $");
            Console.WriteLine($"Total des dépenses : {e.TotalDepenses} $");
            Console.WriteLine($"Dépassement : {e.Depassement} $");
        }
    }
}
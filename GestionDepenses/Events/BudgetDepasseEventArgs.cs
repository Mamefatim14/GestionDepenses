using System;

namespace GestionDepenses.Events
{
    public class BudgetDepasseEventArgs : EventArgs
    {
        public double BudgetMaximum { get; set; }

        public double TotalDepenses { get; set; }

        public double Depassement { get; set; }

        public BudgetDepasseEventArgs(double budgetMaximum, double totalDepenses)
        {
            BudgetMaximum = budgetMaximum;
            TotalDepenses = totalDepenses;
            Depassement = totalDepenses - budgetMaximum;
        }
    }
}
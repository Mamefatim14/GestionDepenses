using System;

namespace GestionDepenses.Events
{
    public class BudgetDepasseEventArgs : EventArgs
    {
        public double BudgetMaximum { get; }

        public double TotalDepenses { get; }

        public double Depassement { get; }

        public BudgetDepasseEventArgs(double budgetMaximum, double totalDepenses)
        {
            BudgetMaximum = budgetMaximum;
            TotalDepenses = totalDepenses;
            Depassement = totalDepenses - budgetMaximum;
        }
    }
}
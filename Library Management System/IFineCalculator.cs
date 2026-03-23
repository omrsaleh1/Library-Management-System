using System;
using System.Collections.Generic;
using System.Text;

namespace Library_Management_System
{
     public interface IFineCalculator
    {
        abstract double CalculateFine(int dayLate);

        public class FineCalculator : IFineCalculator
        {
            public double CalculateFine(int daysLate)
            {
                return daysLate * 2; // simple rule
            }
        }

    }

}

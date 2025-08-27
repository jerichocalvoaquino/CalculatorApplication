using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalculatorApplication
{
    public delegate T Information<T>(T arg1, T arg2);
    internal class CalculatorClass
    {
       
        public Information<string> info;

        private Formula<double> calculateEvent;
        public event Formula<double> CalculatorEvent
        {
            add
            {
                Console.WriteLine("Added the Delegate");
                CalculateEvent
            }
                }

        public static double GetSum (double sum)
        {
            return num1 + num2;
        }
        public static double GetDifference(double sub)
        {
            return num1 + num2;
        }

    }
}

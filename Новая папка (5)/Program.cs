using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace прак_12
{
    class Calculator
    {
        public double a;
        public double b;
        public static double Add(double a, double b) { return a + b; }
        public static double Subtract(double a, double b) { return a - b; }
        public static double Multiply(double a, double b) { return a * b; }
        public static double Divide(double a, double b)
        {
            if (b == 0)
            {
                Console.WriteLine("Деление на ноль невозможно.");
                return 0;
            }
            else
                return a / b;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            double a = 36;
            double b = 4;
            Console.WriteLine($"{a} + {b} = {Calculator.Add(a,b)}");
            Console.WriteLine($"{a} - {b} = {Calculator.Subtract(a,b)}");
            Console.WriteLine($"{a} * {b} = {Calculator.Multiply(a,b)}");
            Console.WriteLine($"{a} / {b} = {Calculator.Divide(a,b)}");
            Console.ReadLine();
        }
    }
}
    
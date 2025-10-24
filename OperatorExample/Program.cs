using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OperatorExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Add();
            Sub();
            Mul();
            Div();
            Mod();
        }
        private static void Add()
        {
            Console.WriteLine("Enter the number");
            int a = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter the number");
            int b = Convert.ToInt32(Console.ReadLine());
            int c = a + b;
            Console.WriteLine("Addition of number {0} and {1}: {2}", a, b, c);
        }
        private static void Sub()
        {
            Console.WriteLine("Enter the number");
            int a = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter the number");
            int b = Convert.ToInt32(Console.ReadLine());
            int c = a - b;
            Console.WriteLine("Subtraction of number {0} and {1}: {2}", a, b, c);
        }
        private static void Mul()
        {
            Console.WriteLine("Enter the number");
            int a = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter the number");
            int b = Convert.ToInt32(Console.ReadLine());
            int c = a * b;
            Console.WriteLine("Multiplication of number {0} and {1}: {2}", a, b, c);
        }
        private static void Div()
        {
            Console.WriteLine("Enter the number");
            int a = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter the number");
            int b = Convert.ToInt32(Console.ReadLine());
            int c = a/b;
            Console.WriteLine("Division of number {0} and {1}: {2}", a, b, c);
        }
        private static void Mod()
        {
            Console.WriteLine("Enter the number");
            int a = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter the number");
            int b = Convert.ToInt32(Console.ReadLine());
            int c = a%b;
            Console.WriteLine("Modules of number {0} and {1}: {2}", a, b, c);
        }
    }
}

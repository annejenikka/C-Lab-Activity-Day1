using System;
namespace Day1_Activity4_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("insert the number1?");
            int number1 = int.Parse(Console.ReadLine());
            Console.WriteLine("insert the number2?");
            int number2 = int.Parse(Console.ReadLine());

            int Sum = (number1+number2);
            Console.WriteLine($"Sum:{Sum}");
            int Difference = (number1 - number2);
            Console.WriteLine($"Difference:{Difference}");
            int Product = (number1 * number2);
            Console.WriteLine($"Product:{Product}");
            double Quotient = (number1 / number2);
            Console.WriteLine($"Quotient:{Quotient}");


            
            
          
            
        }
    }
}


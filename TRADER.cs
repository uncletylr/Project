using System;

namespace MathApp
{

    class MathProgram
    {

        static void Main(string[] args)
        {
            double number1 = 8.24;
            double number2 = -12.0;
            double baseNum = 31.0;
            double exponent = 3.0;


            Console.WriteLine("Total Value of " + number2 + " is: " + Math.Abs(number2));
            Console.WriteLine("Higher value between " + number1 + " and 10 is: " + Math.Max(number1, 10));
            Console.WriteLine(baseNum + " to the power of " + exponent + " is: " + Math.Pow(baseNum, exponent));
            Console.WriteLine("Sqaure root of 144 is: " + Math.Sqrt(144));
            Console.WriteLine("Ceiling value of " + number1 + " is: " + Math.Ceiling(number1));

            Console.WriteLine("\nPress a key to exit");
            Console.ReadKey();
        }
    }
}
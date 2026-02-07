using System;

namespace ComputeAverageApp
{

    class ComputeAverageProgram
    {


        static void Main(string[] args)
        {


            Console.WriteLine("Enter 5 different grades separated by new line:");

            double grd1 = Convert.ToDouble(Console.ReadLine());
            double grd2 = Convert.ToDouble(Console.ReadLine());
            double grd3 = Convert.ToDouble(Console.ReadLine());
            double grd4 = Convert.ToDouble(Console.ReadLine());
            double grd5 = Convert.ToDouble(Console.ReadLine());

            double average = (grd1 + grd2 + grd3 + grd4 + grd5) / 5;
            double roundedAverage = Math.Round(average);

            Console.WriteLine(" The Total Average is: " + average + " and round off to " + roundedAverage);
            Console.WriteLine(" Press a key to exit: ");
            Console.ReadKey();

        }

    }
}

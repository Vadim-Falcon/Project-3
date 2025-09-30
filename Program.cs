using System;

namespace ConsoleApp7
{
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            //Вираз 1
            Console.Write("Введіть значення x: ");
            double x = Convert.ToDouble(Console.ReadLine());
            double y = Math.Pow(x, 2);
            Console.WriteLine(Math.Cos(y) + Math.Sin(y));


            //Вираз 2
            Console.Write("Введіть значення x2: ");
            double x2 = Convert.ToDouble(Console.ReadLine());
            double y2 = Math.Cos(2 * x2);
            Console.WriteLine(y2);




        }
    }
}
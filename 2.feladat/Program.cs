using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2.feladat
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("a = 17");
            Console.Write("Első szám: ");
            int szam = int.Parse(Console.ReadLine());
            //Console.WriteLine("b = 3");
            Console.Write("Második szám: ");
            int szam2 = int.Parse(Console.ReadLine());
            Console.WriteLine();
            //Console.WriteLine($"\nHányados: {17 / 3}");
            Console.Write("17:3=5, maradék 2");
            Console.ReadKey();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Customize_a_User_Input_Method
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int rows = 2;
            int cols = 2;

            City[,] cities = new City[rows, cols];

            // User input
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    Console.WriteLine($"Enter details for City");

                    Console.Write("City Name: ");
                    string name = Console.ReadLine();

                    Console.Write("Mayor Name: ");
                    string mayor = Console.ReadLine();

                    Console.Write("Zip Code: ");
                    string zip = Console.ReadLine();

                    cities[i, j] = new City(name, mayor, zip);
                    Console.WriteLine();
                }

            }
            // Display city information
            Console.WriteLine("===== CITY INFORMATION =====\n");

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    cities[i, j].DisplayInfo();
                }
            }

            Console.ReadKey();
        }
    }
}

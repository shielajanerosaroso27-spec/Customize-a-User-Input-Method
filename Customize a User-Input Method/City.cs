using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Customize_a_User_Input_Method
{
    internal class City
    {

        //Rosaroso, Shiela Jane B.
        //IT402P

        // Properties
        public string cityName { get; set; }
        public string MayorName { get; set; }
        public string ZipCode { get; set; }

        // Constructor
        public City(string name, string mayorName, string zipCode)
        {
            cityName = cityName;
            MayorName = mayorName;
            ZipCode = zipCode;
        }

        // Method to display city information
        public void DisplayInfo()
        {
            Console.WriteLine($"City Name  : {cityName}");
            Console.WriteLine($"Mayor Name : {MayorName}");
            Console.WriteLine($"Zip Code   : {ZipCode}");
            Console.WriteLine();
        }
    }
}

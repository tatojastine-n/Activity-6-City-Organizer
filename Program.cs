using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace City_Organizer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> cities = new List<string>();
            string input;

            Console.WriteLine("Enter city names (type 'exit' to finish):");

            while (true)
            {
                Console.Write("City name: ");
                input = Console.ReadLine().Trim();

                if (input.ToLower() == "exit")
                {
                    break;
                }

                if (!string.IsNullOrWhiteSpace(input))
                {
                    cities.Add(input);
                }
            }
            if (cities.Count > 0)
            {          
                List<string> uniqueCities = cities.Distinct().ToList();
                uniqueCities.Sort();

                Console.WriteLine("\nCities in alphabetical order (without duplicates):");
                foreach (string city in uniqueCities)
                {
                    Console.WriteLine($"- {city}");
                }
            }
            else
            {
                Console.WriteLine("\nNo cities were entered.");
            }
        }
    }
}

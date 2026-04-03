using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OperatorsAssignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Instantiation of the first Employee object, assigning the values to its properties
            Employee employee1 = new Employee()
            {
                Id = 1, // Sets Id property's value to 1
                FirstName = "Spongebob", // Sets FirstName property's value to "Spongebob"
                LastName = "Squarepants" // Sets LastName property's value to "Squarepants"
            };

            // Instantiation of the second Employee object, assigning the values to its properties
            Employee employee2 = new Employee()
            {
                Id = 1, // Sets Id property's value to 2
                FirstName = "Squidward", // Sets FirstName property's value to "Squidward"
                LastName = "Tentacles" // Sets LastName property's value to "Tentacles"
            };

            // Compare the two employees using overloaded == operator
            bool isEqual = employee1 == employee2;

            // Display results of comparison
            Console.WriteLine($"Employee 1 ID: {employee1.Id}, Name: {employee1.FirstName} {employee1.LastName}");
            Console.WriteLine($"Employee 2 ID: {employee2.Id}, Name: {employee2.FirstName} {employee2.LastName}");
            Console.WriteLine($"Are the employees equal based on ID? {isEqual}");

            // Keep console window open
            Console.WriteLine("\nPress any key to terminate the program...");
            Console.ReadKey();
        }
    }
}

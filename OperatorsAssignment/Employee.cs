using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OperatorsAssignment
{
    public class Employee
    {
        // Properties to store employee details
        public int Id { get; set; } // Get and set employee id    
        public string FirstName { get; set; } // Get and set first name
        public string LastName { get; set; } // Get and set last name

        public static bool operator ==(Employee employee1, Employee employee2) // Overloaded operator declaration
        {
            // Checks if employee1 and employee2 are null, and if they are, returns as true
            if (ReferenceEquals(employee1, employee2))
                return true;

            // Checks if one of the employees is null and the other isn't, which returns as false
            if (employee1 is null || employee2 is null)
                return false;

            // Compare employee1 and employee2 using the Id properties of both objects
            return employee1.Id == employee2.Id;
        }

        // Overloads the != operator to compare two employees and their respective objects based on their Id properties
        public static bool operator !=(Employee employee1, Employee employee2)
        {
            // Return negation of the == operator
            return !(employee1 == employee2);
        }
    }
}

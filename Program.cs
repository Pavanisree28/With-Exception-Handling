using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace With_Exception_Handling
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Enter the first number:");
                int num1 = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Enter the second number:");
                int num2 = Convert.ToInt32(Console.ReadLine());
                int result = num1 / num2;
                Console.WriteLine("The result of division is: " + result);

            }
           
            catch (DivideByZeroException)
            {
                Console.WriteLine("Cannot divide by zero. Please enter a non-zero second number.");
            }
            
        }
    }
}

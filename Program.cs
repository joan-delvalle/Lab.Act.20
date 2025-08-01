using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab.Act._20
{
    internal class Program
    {
        static void Main(string[] args)
        {
                Console.WriteLine("Enter a password:");
                string password = Console.ReadLine();

                bool hasDigit = false, hasUpper = false;
                foreach (char c in password)
                {
                    if (char.IsDigit(c)) hasDigit = true;
                    else if (char.IsUpper(c)) hasUpper = true;
                }

                if (password.Length < 8)
                    Console.WriteLine("- Password must be at least 8 characters long.");
                if (!hasDigit)
                    Console.WriteLine("- Password must include at least one number.");
                if (!hasUpper)
                    Console.WriteLine("- Password must include at least one uppercase letter.");

                if (password.Length >= 8 && hasDigit && hasUpper)
                    Console.WriteLine("Password is valid!");
            
        }
    }
}



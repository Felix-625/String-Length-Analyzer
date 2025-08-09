using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace String_Length_Analyzer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] passwords = new string[4];

            Console.WriteLine("Enter 4 passwords:");

            // Get 4 passwords from user
            for (int i = 0; i < 4; i++)
            {
                Console.Write($"Password #{i + 1}: ");
                passwords[i] = Console.ReadLine();
            }

            Console.WriteLine("\nPassword Validation Results:");

            // Validate each password
            foreach (string password in passwords)
            {
                bool isValid = true;

                // Check minimum length
                if (password.Length < 6)
                {
                    isValid = false;
                }

                // Check for at least one uppercase letter
                bool hasUppercase = false;
                foreach (char c in password)
                {
                    if (char.IsUpper(c))
                    {
                        hasUppercase = true;
                        break;
                    }
                }

                if (!hasUppercase)
                {
                    isValid = false;
                }

                // Output result
                Console.WriteLine($"{password}: {(isValid ? "Valid" : "Invalid")}");
            }
        }
    }
}

using System;
using System.Linq;

namespace Bakery_Registration
{
    class Program
    {
        static User[] users = new User[10];
        static int userCount = 0;

        static void Main(string[] args)
        {
            try
            {
                users[userCount++] = new Employee
                {
                    Name = "Kamran",
                    Email = "kamran@bakery.com",
                    Password = "Strong@123",
                    JobTitle = "Baker"
                };

                users[userCount++] = new Customer
                {
                    Name = "Leyla",
                    Email = "leyla@gmail.com",
                    Password = "Sweet@123",
                    LoyaltyPoints = 150
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine("Failed to add mock user: " + ex.Message);
            }

            while (true)
            {
                Console.WriteLine("\n1 - Register\n2 - Login\n3 - Exit");
                string choice = Console.ReadLine();

                if (choice == "1")
                    RegisterUser();
                else if (choice == "2")
                    LoginUser();
                else if (choice == "3")
                    break;
                else
                    Console.WriteLine("Invalid choice.");
            }
        }

        static void RegisterUser()
        {
            if (userCount >= users.Length)
            {
                Console.WriteLine("User limit reached.");
                return;
            }

            Console.WriteLine("Select user type: 1-Employee, 2-Customer");
            string type = Console.ReadLine();

            Console.WriteLine("Enter Name:");
            string name = Console.ReadLine();

            string email;
            while (true)
            {
                Console.WriteLine("Enter Email (must contain '@' and end with '.com'):");
                email = Console.ReadLine();
                if (email.Contains("@") && email.EndsWith(".com"))
                    break;
                Console.WriteLine("Bad email format, try again.");
            }

            string password;
            while (true)
            {
                Console.WriteLine("Enter Password (min 6 chars, 1 uppercase, 1 special char):");
                password = Console.ReadLine();

                bool hasUpper = false, hasSpecial = false;
                if (password.Length >= 6)
                {
                    foreach (char c in password)
                    {
                        if (char.IsUpper(c)) hasUpper = true;
                        if (!char.IsLetterOrDigit(c)) hasSpecial = true;
                    }
                }
                if (hasUpper && hasSpecial) break;
                Console.WriteLine("Password requirements not met, try again.");
            }

            try
            {
                if (type == "1")
                {
                    Console.WriteLine("Enter Job Title:");
                    string jobTitle = Console.ReadLine();

                    users[userCount++] = new Employee
                    {
                        Name = name,
                        Email = email,
                        Password = password,
                        JobTitle = jobTitle
                    };
                }
                else if (type == "2")
                {
                    Console.WriteLine("Enter Loyalty Points (number):");
                    int points;
                    while (!int.TryParse(Console.ReadLine(), out points))
                        Console.WriteLine("Invalid number, try again.");

                    users[userCount++] = new Customer
                    {
                        Name = name,
                        Email = email,
                        Password = password,
                        LoyaltyPoints = points
                    };
                }
                else
                {
                    Console.WriteLine("Invalid user type.");
                }

                Console.WriteLine("Registration successful!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Registration failed: " + ex.Message);
            }
        }

        static void LoginUser()
        {
            Console.WriteLine("Enter Email:");
            string email = Console.ReadLine();

            Console.WriteLine("Enter Password:");
            string password = Console.ReadLine();

            for (int i = 0; i < userCount; i++)
            {
                if (users[i].Email == email && users[i].Password == password)
                {
                    Console.WriteLine($"\nWelcome, {users[i].Name}!");
                    users[i].DisplayInfo();
                    return;
                }
            }
            Console.WriteLine("Incorrect email or password.");
        }
    }
}

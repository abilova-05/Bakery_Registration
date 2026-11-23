using System;
namespace Bakery_Registration
{
    class Employee : User
    {
        private string jobTitle;

        public string JobTitle
        {
            get => jobTitle;
            set => jobTitle = value;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"Employee Name: {Name}");
            Console.WriteLine($"Email: {Email}");
            Console.WriteLine($"Job Title: {JobTitle}");
        }
    }
}

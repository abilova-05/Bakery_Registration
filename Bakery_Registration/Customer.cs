using System;
namespace Bakery_Registration
{
    class Customer : User
    {
        private int loyaltyPoints;

        public int LoyaltyPoints
        {
            get => loyaltyPoints;
            set => loyaltyPoints = value;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"Customer Name: {Name}");
            Console.WriteLine($"Email: {Email}");
            Console.WriteLine($"Loyalty Points: {LoyaltyPoints}");
        }
    }
}

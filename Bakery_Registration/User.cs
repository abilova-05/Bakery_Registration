using System;
namespace Bakery_Registration
{
    abstract class User
    {
        private string name;
        private string email;
        private string password;

        public string Name
        {
            get => name;
            set => name = value;
        }

        public string Email
        {
            get => email;
            set
            {
                if (IsValidEmail(value))
                    email = value;
                else
                    throw new Exception("Invalid email format!");
            }
        }

        public string Password
        {
            get => password;
            set
            {
                if (IsValidPassword(value))
                    password = value;
                else
                    throw new Exception("Password does not meet requirements!");
            }
        }

        private bool IsValidEmail(string em)
        {
            return em.Contains("@") && em.EndsWith(".com");
        }

        private bool IsValidPassword(string pass)
        {
            if (pass.Length < 6) return false;
            bool hasUpper = false, hasSpecial = false;
            foreach (char c in pass)
            {
                if (char.IsUpper(c)) hasUpper = true;
                if (!char.IsLetterOrDigit(c)) hasSpecial = true;
            }
            return hasUpper && hasSpecial;
        }

        public abstract void DisplayInfo();

        public virtual void UpdateInfo()
        {
            Console.WriteLine("Information updated.");
        }
    }
}

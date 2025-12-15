namespace Interfaces
{
    public class PasswordValidator : IValidator
    {
        private string password;

        public PasswordValidator(string password)
        {
            this.password = password;
        }

        public bool Validate()
        {
            if (password.Length < 8)
                return false;

            bool hasDigit = false;
            bool hasUpper = false;

            foreach (char c in password)
            {
                if (char.IsDigit(c)) hasDigit = true;
                if (char.IsUpper(c)) hasUpper = true;
            }

            return hasDigit && hasUpper;
        }
    }
}

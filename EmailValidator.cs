using System.Text.RegularExpressions;


namespace Interfaces
{
    public class EmailValidator : IValidator
    {
        private string email;

        public EmailValidator(string email)
        {
            this.email = email;
        }

        public bool Validate()
        {
            return Regex.IsMatch(email,
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }
    }
}
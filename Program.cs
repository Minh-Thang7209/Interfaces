namespace Interfaces;

class Program
{
    static void Main(string[] args)
    {
         // Завдання 1
            IRemoteControl tv = new TvRemoteControl();
            IRemoteControl radio = new RadioRemoteControl();

            tv.TurnOn();
            tv.SetChannel(5);
            tv.TurnOff();

            Console.WriteLine();

            radio.TurnOn();
            radio.SetChannel(101);
            radio.TurnOff();

            Console.WriteLine("\n----------------------\n");

            // Завдання 2
            IValidator emailValidator = new EmailValidator("test@mail.com");
            IValidator passwordValidator = new PasswordValidator("Password1");

            Console.WriteLine($"Email валідний: {emailValidator.Validate()}");
            Console.WriteLine($"Пароль валідний: {passwordValidator.Validate()}");
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLIFrameWork.CommandHandlers.Commands
{
    public class RegisterUserCommand : ICommand
    {
        public bool Matches(string input)
        {
            var words = input.Split(' ');
            return words.Length == 3 && words[0] == "RegisterUser";
        }

        public void Execute(string input)
        {
            var words = input.Split(' ');
            var email = words[1];
            var password = words[2];

            // Placeholder for controller call
            Console.WriteLine($"User registered with email: {email}, password: {password}");
        }
    }
}

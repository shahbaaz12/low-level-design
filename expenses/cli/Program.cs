using CLIFrameWork.CommandHandlers;
using CLIFrameWork.CommandHandlers.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLIFrameWork
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var cx = new CommandExecutor(); // Command Executor instance to manage commands

            var registerUserCommand = new RegisterUserCommand(); // Sample Command 
          
            cx.Add(registerUserCommand);
           
            Console.WriteLine("Enter a command (e.g., RegisterUser demo@example.org sample):");

            var input = Console.ReadLine();

            while (!string.IsNullOrEmpty(input))
            {
                cx.Execute(input); // Execute the command based on user input
                Console.WriteLine("Enter a command (e.g., RegisterUser demo@example.org sample):");
                input = Console.ReadLine();
            }
        }
    }
}

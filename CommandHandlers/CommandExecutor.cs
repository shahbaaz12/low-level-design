using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLIFrameWork.CommandHandlers
{
    public class CommandExecutor
    {
        private readonly List<ICommand> _commands = new List<ICommand>();

        public void Add(ICommand command)
        {
            _commands.Add(command);
        }
        public void Remove(ICommand command)
        {
            _commands.Remove(command);
        }

        public void Execute(string input)
        {
            foreach (var command in _commands)
            {
                if (command.Matches(input))
                {
                    command.Execute(input);
                    return;
                }
            }
            Console.WriteLine("Command Unknown");

        }
    }
}

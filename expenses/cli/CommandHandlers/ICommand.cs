using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLIFrameWork.CommandHandlers
{
    public  interface ICommand
    {
        bool Matches(string input);
        void Execute(string input);
    }
}

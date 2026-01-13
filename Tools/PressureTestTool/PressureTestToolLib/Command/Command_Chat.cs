using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PressureTestToolLib
{
    class Command_Chat : AbstractCommand
    {
        public Command_Chat()
        {
            Key = "chat";
        }

        public override void Excute(Parameter parameter)
        {
            ClientManager.inst.AddRequest(LogicType.Chat, parameter.ParamList);
        }

        public override string GetHelp()
        {
            string help = $"{Key} Usage: {Key} index ,all of the added clients do chat logic";
            return help;
        }
    }
}

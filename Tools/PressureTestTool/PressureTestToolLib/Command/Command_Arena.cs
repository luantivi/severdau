using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PressureTestToolLib
{
    class Command_Arena : AbstractCommand
    {
        public Command_Arena()
        {
            Key = "arena";
        }

        public override void Excute(Parameter parameter)
        {
            ClientManager.inst.AddRequest(LogicType.Arena, parameter.ParamList);
        }

        public override string GetHelp()
        {
            string help = $"{Key} Usage: {Key} index ,all of the added clients do enter arena logic";
            return help;
        }
    }
}

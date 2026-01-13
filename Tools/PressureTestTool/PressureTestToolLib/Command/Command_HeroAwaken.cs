using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PressureTestToolLib
{
    class Command_HeroAwaken : AbstractCommand
    {
        public Command_HeroAwaken()
        {
            Key = "heroawaken";
        }

        public override void Excute(Parameter parameter)
        {
            ClientManager.inst.AddRequest(LogicType.HeroAwaken, parameter.ParamList);
        }

        public override string GetHelp()
        {
            string help = $"{Key} Usage: {Key} index ,all of the added clients do hero awaken logic";
            return help;
        }
    }
}

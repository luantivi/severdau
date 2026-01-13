using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PressureTestToolLib
{
    class Command_HeroLevelUp : AbstractCommand
    {
        public Command_HeroLevelUp()
        {
            Key = "herolevelup";
        }

        public override void Excute(Parameter parameter)
        {
            ClientManager.inst.AddRequest(LogicType.HeroLevelUp, parameter.ParamList);
        }

        public override string GetHelp()
        {
            string help = $"{Key} Usage: {Key} index ,all of the added clients do hero level up logic";
            return help;
        }
    }
}

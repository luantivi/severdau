using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PressureTestToolLib
{
    class Command_Recharge : AbstractCommand
    {
        public Command_Recharge()
        {
            Key = "recharge";
        }

        public override void Excute(Parameter parameter)
        {
            ClientManager.inst.AddRequest(LogicType.Recharge, parameter.ParamList);
        }

        public override string GetHelp()
        {
            string help = $"{Key} Usage: {Key} index ,all of the added clients do recharge logic";
            return help;
        }
    }
}

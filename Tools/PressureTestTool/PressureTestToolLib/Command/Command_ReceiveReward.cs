using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PressureTestToolLib
{
    class Command_ReceiveReward : AbstractCommand
    {
        public Command_ReceiveReward()
        {
            Key = "receive";
        }

        public override void Excute(Parameter parameter)
        {
            ClientManager.inst.AddRequest(LogicType.ReceiveReward, parameter.ParamList);
        }

        public override string GetHelp()
        {
            string help = $"{Key} Usage: {Key} index , all of the added clients do receive reward logic";
            return help;
        }
    }
}

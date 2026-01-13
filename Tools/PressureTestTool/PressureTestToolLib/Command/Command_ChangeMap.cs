using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PressureTestToolLib
{
    class Command_ChangeMap : AbstractCommand
    {
        public Command_ChangeMap()
        {
            Key = "changemap";
        }

        public override void Excute(Parameter parameter)
        {
            ClientManager.inst.AddRequest(LogicType.ChangeMap, parameter.ParamList);
        }

        public override string GetHelp()
        {
            string help = $"{Key} Usage: {Key} mapId,all of the added clients do change map logic";
            return help;
        }
    }
}

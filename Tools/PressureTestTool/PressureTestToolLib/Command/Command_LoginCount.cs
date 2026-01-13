using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PressureTestToolLib
{
    class Command_LoginCount : AbstractCommand
    {
        public Command_LoginCount()
        {
            Key = "logincount";
        }

        public override void Excute(Parameter parameter)
        {
            ClientManager.inst.GetLoginCount();
        }

        public override string GetHelp()
        {
            string help = $"{Key} Usage: {Key} mapId,all of the added clients do get login count logic";
            return help;
        }
    }
}

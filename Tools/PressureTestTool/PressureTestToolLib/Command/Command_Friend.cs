using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PressureTestToolLib
{
    class Command_SearchFriend : AbstractCommand
    {
        public Command_SearchFriend()
        {
            Key = "search";
        }

        public override void Excute(Parameter parameter)
        {
            ClientManager.inst.AddRequest(LogicType.SearchFriend, parameter.ParamList);
        }

        public override string GetHelp()
        {
            string help = $"{Key} Usage: {Key} index ,all of the added clients do search friend logic";
            return help;
        }
    }

    class Command_AddFriend : AbstractCommand
    {
        public Command_AddFriend()
        {
            Key = "addfriend";
        }

        public override void Excute(Parameter parameter)
        {
            ClientManager.inst.AddRequest(LogicType.AddFriend, parameter.ParamList);
        }

        public override string GetHelp()
        {
            string help = $"{Key} Usage: {Key} index ,all of the added clients do add friend logic";
            return help;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PressureTestToolLib
{
    class Command_CompleteTask : AbstractCommand
    {
        public Command_CompleteTask()
        {
            Key = "task";
        }

        public override void Excute(Parameter parameter)
        {
            ClientManager.inst.AddRequest(LogicType.Task, parameter.ParamList);
        }

        public override string GetHelp()
        {
            string help = $"{Key} Usage: {Key} index ,all of the added clients do complete task logic";
            return help;
        }
    }

    class Command_DoTaskContiously : AbstractCommand
    {
        public Command_DoTaskContiously()
        {
            Key = "contask";
        }

        public override void Excute(Parameter parameter)
        {
            ClientManager.inst.AddRequest(LogicType.DoTaskContinously, parameter.ParamList);
        }

        public override string GetHelp()
        {
            string help = $"{Key} Usage: {Key} index ,all of the added clients do task continously logic";
            return help;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PressureTestToolLib
{  
    class Command_HeroOperateCRUD : AbstractCommand
    {
        public Command_HeroOperateCRUD()
        {
            Key = "heroop";
        }

        public override void Excute(Parameter parameter)
        {
            ClientManager.inst.AddRequest(LogicType.HeroOp, parameter.ParamList);
        }

        public override string GetHelp()
        {
            string help = $"{Key} Usage: {Key} index ,all of the added clients do hero operate logic";
            return help;
        }
    }
}

using System.Collections.Generic;

namespace PressureTestToolLib
{
    class Command_Dungeon : AbstractCommand
    {
        public Command_Dungeon()
        {
            Key = "dungeon";
        }

        public override void Excute(Parameter parameter)
        {
            ClientManager.inst.AddRequest(LogicType.Dungeon, parameter.ParamList);
        }

        public override string GetHelp()
        {
            string help = $"{Key} Usage: {Key} dungeonId ,all of the added clients do create dungeon logic";
            return help;
        }
    }
}

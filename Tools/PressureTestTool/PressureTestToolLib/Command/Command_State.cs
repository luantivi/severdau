namespace PressureTestToolLib
{
    class Command_State : AbstractCommand
    {
        public Command_State()
        {
            Key = "state";
        }

        public override void Excute(Parameter parameter)
        {
            ClientManager.inst.AddRequest(LogicType.ChangeState, parameter.ParamList);
        }

        public override string GetHelp()
        {
            string help = $"{Key} Usage: {Key} state,all of the added clients change state to state";
            return help;
        }
    }
}

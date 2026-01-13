namespace PressureTestToolLib
{
    class Handle_State : AbstractHandler
    {
        public override void Run()
        {
            owner?.SetState((State)int.Parse(paramList[0]));
        }
    }
}

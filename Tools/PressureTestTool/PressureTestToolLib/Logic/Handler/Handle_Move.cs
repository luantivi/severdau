namespace PressureTestToolLib
{
    class Handle_Move : AbstractHandler
    {
        public override void Run()
        {
            owner?.SetState(State.MOVE);
        }
    }
}

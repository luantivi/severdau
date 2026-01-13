namespace PressureTestToolLib
{
    class Handle_Battle : AbstractHandler
    {
        public override void Run()
        {
            owner?.Request_Move();
        }
    }
}

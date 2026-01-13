namespace PressureTestToolLib
{
    class Handle_Dungeon : AbstractHandler
    {
        public override void Run()
        {          
            owner?.CreateDungeon(int.Parse(paramList[0]));
        }
    }
}

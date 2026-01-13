namespace ServerModels
{
    public class BattleSoulRingInfo
    {
        public int Pos { get; private set; }
        public int Level { get; private set; }
        public int Year { get; private set; }
        public int SpecId { get; private set; }

        public BattleSoulRingInfo(int pos, int level, int year, int specId)
        {
            Pos = pos;
            Level = level;
            Year = year;
            SpecId = specId;
        }
    }
}

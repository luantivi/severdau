using DataProperty;

namespace ServerModels
{
    public class HiddenWeaponStarModel
    {
        public int Id { get; }
        public int Quality { get; }
        public int Star { get; }
        public bool NeedSpec{ get; }
        public int BattlePower { get; }
        public int StarCostCount { get; }
        public int SmashReward { get; }
        public Data Data { get; }

        public HiddenWeaponStarModel(Data data)
        {
            Data = data;
            Id = data.ID;
            Quality = data.GetInt("Quality");
            Star = data.GetInt("Star");
            BattlePower = data.GetInt("BattlePower");
            NeedSpec = data.GetBoolean("NewSpec");
            StarCostCount = data.GetInt("StarCostCount");
            SmashReward = data.GetInt("SmashReward");
        }
    }
}

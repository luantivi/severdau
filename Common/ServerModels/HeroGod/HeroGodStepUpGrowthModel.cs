using System.Collections.Generic;
using CommonUtility;
using DataProperty;

namespace ServerModels
{
    public class HeroGodStepUpGrowthModel
    {
        public int Id { get; private set; }
        public int GodType { get; private set; }
        public int Step { get; private set; }
        public int NatureRatio { get; private set; }
        public List<int> Triggers { get; private set; }
        public float BattlePowerRatio { get; private set; }
        public int BattlePowerFixValue { get; private set; }

        public HeroGodStepUpGrowthModel(Data data)
        {
            Id = data.ID;
            GodType = data.GetInt("GodType");
            Step = data.GetInt("Step");
            NatureRatio = data.GetInt("NatureRatio");
            BattlePowerRatio = data.GetInt("BattlePowerRatio") * 0.0001f;
            BattlePowerFixValue = data.GetInt("BattlePowerFixValue");
            Triggers = data.GetString("Trigger").ToList('|');
        }
    }
}
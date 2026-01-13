using System.Collections.Generic;
using System.Linq;
using CommonUtility;
using DataProperty;
using EnumerateUtility.SpaceTimeTower;
using Logger;

namespace ServerModels
{
    public class GuideSoulItemModel
    {
        public int Id { get; private set; }
        public int EffectCount { get; private set; }
        public List<int> EffectIdList;
        public int[] SpaceTimeCoinRewards;

        public GuideSoulItemModel(Data data)
        {
            Id = data.ID;
            EffectCount = data.GetInt("EffectCount");
            EffectIdList = data.GetString("EffectIdList").Split('|').ToList().ConvertAll(x => int.Parse(x));
            
            SpaceTimeCoinRewards = new int[2];
            string[] SpaceTimeCoinRewardsStr = StringSplit.GetArray(":",data.GetString("SpaceTimeCoinRewards"));
            if (SpaceTimeCoinRewardsStr.Length < 2)
            {
                Log.Warn($"init GuideSoulItemModel {Id} failed: param error");
                return;
            }
            int coinNum;
            int.TryParse(SpaceTimeCoinRewardsStr[0], out coinNum);
            SpaceTimeCoinRewards[0] = coinNum;
            int.TryParse(SpaceTimeCoinRewardsStr[1], out coinNum);
            SpaceTimeCoinRewards[1] = coinNum;
        }
    }
    
    public class GuideSoulEffectModel
    {
        public int Id { get; private set; }
        public GuideSoulEffectType Type { get; private set; }

        public int Param1;
        //public KeyValuePair<float,float> Param2;

        public GuideSoulEffectModel(Data data)
        {
            Id = data.ID;
            Type = (GuideSoulEffectType)(data.GetInt("SpecType"));
            
            Param1 = data.GetInt("Param_1");
            //Param2 = StringSplit.ParseToFloatPair(data.GetString("Param_2"));
        }
    }
}
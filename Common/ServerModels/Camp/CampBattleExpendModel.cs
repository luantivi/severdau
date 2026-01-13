using CommonUtility;
using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class CampBattleExpendModel
    {
        public int Id { get; private set; }
        public string StrongPointExpend { get; private set; }
        public string NeutralityPointExpend { get; private set; }
        public string CollectionPointExpend { get; private set; }

        public Tuple<int, int> StrongPoint;
        public Tuple<int, int> NeutralityPoint;
        public Tuple<int, int> CollectionPoint;

        public int CDTime;
        public int GiveUpTime;

        public int BattleSpecialEndSpenTime;

        public int AttributeIntensifyTimeSec;
        public int AttributeOneIntensifyValue;
        public int BattleScoreToBox;
        public int FortDungeonHoldScoreUp;
        public int FortDungeonLoseScoreUp;

        public int FortHoldEmailId;
        public int CampBattleAnnoucementListMaxCnt;
        public int BuyOneActionCount;
        public int CampBattleBaseCampScore;
        public CampBattleExpendModel(Data data)
        {
            Id = data.ID;
            StrongPointExpend = data.GetString("StrongPointEexpend");
            string[] arr = StrongPointExpend.Split(new string[] { "|" }, StringSplitOptions.RemoveEmptyEntries);
            StrongPoint = new Tuple<int, int>(arr[0].ToInt(), arr[1].ToInt());

            NeutralityPointExpend = data.GetString("NeutralityPointEexpend");

            arr = NeutralityPointExpend.Split(new string[] { "|" }, StringSplitOptions.RemoveEmptyEntries);
            NeutralityPoint = new Tuple<int, int>(arr[0].ToInt(), arr[1].ToInt());

            CollectionPointExpend = data.GetString("CollectionPointEexpend");
            if (CollectionPointExpend.Contains("|"))
            {
                arr = CollectionPointExpend.Split(new string[] { "|" }, StringSplitOptions.RemoveEmptyEntries);
                CollectionPoint = new Tuple<int, int>(arr[0].ToInt(), arr[1].ToInt());
            }
            else
            {
                CollectionPoint = new Tuple<int, int>(CollectionPointExpend.ToInt(), 0);
            }

            CDTime = data.GetInt("GuardTime");
            GiveUpTime = data.GetInt("GiveUpTime");

            BattleSpecialEndSpenTime = data.GetInt("BattleSpecialEndTime");

            AttributeOneIntensifyValue = data.GetInt("Attribute_One_Intensify_Value");

            BattleScoreToBox = data.GetInt("BattleScoreToBox");
            FortDungeonHoldScoreUp = data.GetInt("FortDungeonHoldScoreUp");
            FortDungeonLoseScoreUp = data.GetInt("FortDungeonLoseScoreUp");
            FortHoldEmailId = data.GetInt("FortHoldEmailId");
            AttributeIntensifyTimeSec = data.GetInt("AttributeIntensifyTime");
            CampBattleAnnoucementListMaxCnt = data.GetInt("CampBattleAnnoucementListMaxCnt");
            BuyOneActionCount = data.GetInt("BuyOneActionCount");
            CampBattleBaseCampScore = data.GetInt("CampBattleBaseCampScore");
        }

    }
}

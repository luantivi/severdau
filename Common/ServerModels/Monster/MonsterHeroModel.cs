using CommonUtility;
using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class MonsterHeroModel
    {
        public int Id;
        public int HeroId;
        public int SkillLevel = 1;
        public int Level = 1;
        public int BattlePower = 1;
        public int AwakenLevel = 1;
        public int StepsLevel = 0;
        //public int EquipIndex;
        //public int HeroPos;
        public Dictionary<NatureType, long> NatureList = new Dictionary<NatureType, long>();
        public int PosCollision;
        public int SoulRingCount;
        public List<int> SoulRingYears = new List<int>();
        public MonsterHeroModel(Data data)
        {
            Id = data.ID;
            //Level = data.GetInt("Level");
            //AwakenLevel = data.GetInt("AwakenLevel");
            //StepsLevel = data.GetInt("StepsLevel");
            //BattlePower = data.GetInt("BattlePower");
            HeroId = data.GetInt("HeroId");
            SkillLevel = data.GetInt("SkillLevel");
            SoulRingCount = data.GetInt("SoulRingCount");
            PosCollision = data.GetInt("PosCollision");
            SoulRingYears = data.GetIntList("SoulRingYears", "|");
            foreach (NatureType item in Enum.GetValues(typeof(NatureType)))
            {
                Property property = data.Get(item.ToString());
                if (property != null)
                {
                    NatureList[item] = property.GetInt();
                }
            }
        }
    }
}

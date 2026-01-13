using CommonUtility;
using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Logger;

namespace ServerModels
{
    public class SpaceTimeTowerLevel
    {
        public int Id { get; private set; }
        private int eventTotalWeight;
        private int heroQualityTotalWeight;
        
        private SortedDictionary<int, int> eventTypeDic;
        private SortedDictionary<int, int> heroQualityWeight;
        private List<int> dungeonList;
        public int ShopId { get; private set;}
        public int HouseId { get; private set; }
        public int BeastSettlementId { get; private set; }

        public SpaceTimeTowerLevel(Data data)
        {
            Id = data.ID;
            
            eventTypeDic = new SortedDictionary<int, int>();
            string[] eventArr = StringSplit.GetArray("|", data.GetString("EventType"));
            string[] unitEvnet;
            foreach (var item in eventArr)
            {
                unitEvnet = StringSplit.GetArray(":", item);
                eventTotalWeight += int.Parse(unitEvnet[1]);
                eventTypeDic.Add(eventTotalWeight, int.Parse(unitEvnet[0]));
            }
            
            heroQualityWeight = new SortedDictionary<int, int>();
            string[] heroQualityArr = StringSplit.GetArray("|", data.GetString("HeroQualityWeight"));
            string[] unitHeroQuality;

            foreach (var item in heroQualityArr)
            {
                unitHeroQuality = StringSplit.GetArray(":", item);
                heroQualityTotalWeight += int.Parse(unitHeroQuality[1]);
                heroQualityWeight.Add(heroQualityTotalWeight, int.Parse(unitHeroQuality[0]));
            }

            dungeonList = new List<int>();
            string[] dungeonListStr = StringSplit.GetArray("|", data.GetString("RandomDungeon"));
            foreach (string dungeon in dungeonListStr)
            {
                dungeonList.Add(int.Parse(dungeon));
            }

            ShopId = data.GetInt("ShopId");
            HouseId = data.GetInt("HouseId");
            BeastSettlementId = data.GetInt("BeastSettlementId");
        }

        public int RandomEventType()
        {
            return GetRandomNumByWeight(eventTypeDic, eventTotalWeight);
        }

        public int RandomHeroQuality()
        {
            return GetRandomNumByWeight(heroQualityWeight, heroQualityTotalWeight);
        }

        private int GetRandomNumByWeight(SortedDictionary<int, int> weightDic, int totalWeight)
        {
            int num = 0;
            int rand = NewRAND.Next(1, totalWeight);
            int cur = 0;
            foreach (var kv in weightDic)
            {
                if (rand > cur && rand <= kv.Key)
                {
                    num = kv.Value;
                    break;
                }
                cur = kv.Key;
            }
            return num;
        }

        public int RandomDungeon()
        {
            int index = NewRAND.Next(0, dungeonList.Count-1);
            return dungeonList[index];
        }
    }
}

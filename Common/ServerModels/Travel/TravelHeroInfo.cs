using CommonUtility;
using DataProperty;
using System.Collections.Generic;

namespace ServerModels.Travel
{
    public class TravelHeroInfo
    {
        public int HeroId { get; set; }
        public int ActivateItem { get; set; }
        public int ActivateNum { get; set; }
        public int MaxLevel { get; set; }

        public TravelHeroInfo(Data data)
        {
            HeroId = data.ID;
            ActivateItem = data.GetInt("itemId");
            ActivateNum = data.GetInt("itemNum");
            MaxLevel = data.GetInt("maxLevel");
        }


        private Dictionary<int, TravelHeroEvent> EventList = new Dictionary<int, TravelHeroEvent>();

        public void AddHeroEvent(TravelHeroEvent eventItem)
        {
            EventList[eventItem.Level] = eventItem;
        }

        public TravelHeroEvent GetLevelEvent(int level)
        {
            TravelHeroEvent info;
            EventList.TryGetValue(level, out info);
            return info;
        }
    }


    public class TravelHeroEvent
    {
        public int HeroId { get; set; }
        public int Level { get; set; }

        public string BoxReward { get; set; }

        private Dictionary<int, int> cardRatios = new Dictionary<int, int>();
        private int cardTotalRatio { get; set; }


        private Dictionary<int, int> friendRatios = new Dictionary<int, int>();
        private int friendTotalRatio { get; set; }

        public TravelHeroEvent(Data data)
        {
            HeroId = data.GetInt("heroId");
            Level = data.GetInt("level");
            BoxReward = data.GetString("BoxReward");

            cardTotalRatio = AddRatio(cardRatios, data.GetString("cardRatio"), "|", ":");
            friendTotalRatio = AddRatio(friendRatios, data.GetString("friendRatio"), "|", ":");
        }
        private int AddRatio(Dictionary<int, int> ratio, string ratioString, string split1, string split2)
        {
            int total = 0;
            ratio.Clear();
            if (!string.IsNullOrEmpty(ratioString))
            {
                string[] ratioArray = StringSplit.GetArray(split1, ratioString);
                foreach (var ratioItem in ratioArray)
                {
                    string[] score = StringSplit.GetArray(split2, ratioItem);
                    int key = int.Parse(score[0]);
                    int value = int.Parse(score[1]);
                    ratio[key] = total;
                    total += value;
                }
            }
            return total;
        }

        public int GetCardId()
        {
            int eventId = 0;
            if (cardTotalRatio > 0)
            {
                int rand = RAND.Range(1, cardTotalRatio);
                foreach (var ratio in cardRatios)
                {
                    if (rand > ratio.Value)
                    {
                        eventId = ratio.Key;
                    }
                    else
                    {
                        break;
                    }
                }
            }
            return eventId;
        }

        public int GetFriendId()
        {
            int eventId = 0;
            if (friendTotalRatio > 0)
            {
                int rand = RAND.Range(1, friendTotalRatio);
                foreach (var ratio in friendRatios)
                {
                    if (rand > ratio.Value)
                    {
                        eventId = ratio.Key;
                    }
                    else
                    {
                        break;
                    }
                }
            }
            return eventId;
        }
    }
}

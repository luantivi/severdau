using CommonUtility;
using DataProperty;
using System.Collections.Generic;

namespace ServerModels
{
    public class DrawCountHerosModel
    {
        public Dictionary<int, int> Ratios = new Dictionary<int, int>();
        public int TotalRatio { get; set; }

        public DrawCountHerosModel(string ratioString)
        {
            TotalRatio = AddRatio(Ratios, ratioString, "_", "-");
        }
        private int AddRatio(Dictionary<int, int> ratio, string ratioString, string split1, string split2)
        {
            int total = 0;
            ratio.Clear();
            if (!string.IsNullOrEmpty(ratioString))
            {
                string[] ratioArray = CommonUtility.StringSplit.GetArray(split1, ratioString);
                foreach (var ratioItem in ratioArray)
                {
                    string[] score = CommonUtility.StringSplit.GetArray(split2, ratioItem);
                    int key = int.Parse(score[0]);
                    int value = int.Parse(score[1]);
                    ratio[key] = total;
                    total += value;
                }
            }
            return total;
        }
    }
    public class DrawQualityModel
    {
        public int Id { get; set; }
        public int BlessingMax { get; set; }
        public int RefreshBlessing { get; set; }
        public int CostType { get; set; }
        public Dictionary<int, int> Announces = new Dictionary<int, int>();
        public int Single { get; set; }
        public int SingleDiscount { get; set; }
        public int ContinuousNum { get; set; }
        public int Continuous { get; set; }
        public int ContinuousDiscount { get; set; }
        public Dictionary<int, int> CostRatio = new Dictionary<int, int>();
        public int CostTotalRatio { get; set; }

        public int SingleFree { get; set; }
        public Dictionary<int, int> FreeRatio = new Dictionary<int, int>();
        public int FreeTotalRatio { get; set; }

        public int SingleItem { get; set; }
        public int ContinuousItem { get; set; }
        public Dictionary<int, int> ItemRatio = new Dictionary<int, int>();
        public int ItemTotalRatio { get; set; }

        public Dictionary<int, int> BlessingHeroRatio = new Dictionary<int, int>();
        public int BlessingHeroTotalRatio { get; set; }

        public Dictionary<int, DrawCountHerosModel> FirstHeroIds = new Dictionary<int, DrawCountHerosModel>();
        public Dictionary<int, DrawCountHerosModel> ContinuousFirstHeroIds = new Dictionary<int, DrawCountHerosModel>();
        public int MaxBlessingQuality { get; set; }
        public int MaxQuality { get; set; }
        public int MaxQualityCount { get; set; }
        public int MinQuality { get; set; }
        public int MinQualityCount { get; set; }
        public int NoSameQuality { get; set; }
        public DrawQualityModel(Data data)
        {
            Id = data.ID;
            BlessingMax = data.GetInt("BlessingMax");
            RefreshBlessing = data.GetInt("RefreshBlessing");
            CostType = data.GetInt("CostType");
            List<string> announceString = data.GetStringList("Announce", "|");
            foreach (var item in announceString)
            {
                string[] id = StringSplit.GetArray(":", item);
                Announces[int.Parse(id[0])] = int.Parse(id[1]);
            }

            Single = data.GetInt("Single");
            SingleDiscount = data.GetInt("SingleDiscount");
            ContinuousNum = data.GetInt("ContinuousNum");
            Continuous = data.GetInt("Continuous");
            ContinuousDiscount = data.GetInt("ContinuousDiscount");

            SingleFree = data.GetInt("SingleFree");

            SingleItem = data.GetInt("SingleItem");
            ContinuousItem = data.GetInt("ContinuousItem");

            string costRatioString = data.GetString("CostRatio");
            CostTotalRatio = AddRatio(CostRatio, costRatioString);

            string freeRatioString = data.GetString("FreeRatio");
            FreeTotalRatio = AddRatio(FreeRatio, freeRatioString);

            string itemRatioString = data.GetString("ItemRatio");
            ItemTotalRatio = AddRatio(ItemRatio, itemRatioString);

            string blessingHeroRatioString = data.GetString("BlessingHeroRatio");
            BlessingHeroTotalRatio = AddRatio(BlessingHeroRatio, blessingHeroRatioString);

            Dictionary<int, int> dic;
            List<string> firstHeroListString = data.GetStringList("FirstHeroIds", "|");
            if (firstHeroListString.Count > 0)
            {
                foreach (var heroListString in firstHeroListString)
                {
                    dic = new Dictionary<int, int>();
                    string[] heroList = StringSplit.GetArray(":", heroListString);
                    int key = int.Parse(heroList[0]);
                    //AddRatio(dic, heroList[1], "_", "-");
                    FirstHeroIds[key] = new DrawCountHerosModel(heroList[1]);
                }
            }

            List<string> continuousHeroListString = data.GetStringList("ContinuousFirstHeroIds", "|");
            if (continuousHeroListString.Count > 0)
            {
                foreach (var heroListString in continuousHeroListString)
                {
                    dic = new Dictionary<int, int>();
                    string[] heroList = StringSplit.GetArray(":", heroListString);
                    int key = int.Parse(heroList[0]);
                    //AddRatio(dic, heroList[1], "_", "-");
                    ContinuousFirstHeroIds[key] = new DrawCountHerosModel(heroList[1]);
                }
            }

            MaxBlessingQuality = data.GetInt("MaxBlessingQuality");
            MaxQuality = data.GetInt("MaxQuality");
            MaxQualityCount = data.GetInt("MaxQualityCount");
            MinQuality = data.GetInt("MinQuality");
            MinQualityCount = data.GetInt("MinQualityCount");
            NoSameQuality = data.GetInt("NoSameQuality");
        }

        private int AddRatio(Dictionary<int, int> ratio, string ratioString)
        {
            int total = 0;
            ratio.Clear();
            if (!string.IsNullOrEmpty(ratioString))
            {
                string[] ratioArray = CommonUtility.StringSplit.GetArray("|", ratioString);
                foreach (var ratioItem in ratioArray)
                {
                    string[] score = CommonUtility.StringSplit.GetArray(":", ratioItem);
                    int key = int.Parse(score[0]);
                    int value = int.Parse(score[1]);
                    ratio[key] = total;
                    total += value;
                }
            }
            return total;
        }

        public bool CheckHasFree()
        {
            return SingleFree > 0;
        }

        public bool CheckHasSingleItem()
        {
            return SingleItem > 0;
        }

        public bool CheckHasContinuousItem()
        {
            return ContinuousItem > 0;
        }

        public bool CheckHasCost()
        {
            return CostType > 0;
        }

        public DrawCountHerosModel GetCountHeroIds(bool isSingle, DrawCounterItem count)
        {
            DrawCountHerosModel item;
            if (isSingle)
            {
                FirstHeroIds.TryGetValue(count.Single, out item);
            }
            else
            {
                ContinuousFirstHeroIds.TryGetValue(count.Continuous, out item);
            }
            return item;
        }
    }
}

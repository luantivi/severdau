using DataProperty;
using System.Collections.Generic;
using System.Linq;

namespace ServerModels
{
    public class GardenExchangeShopModel
    {
        public int Id => Data.ID;
        public int Period { get; }
        public List<ItemBasicInfo> CostItems { get; }
        public List<ItemBasicInfo> RewardItems { get; }

        public Data Data { get; }

        public GardenExchangeShopModel(Data data)
        {
            Data = data;
            Period = data.GetInt("Period");
            CostItems = data.GetString("Cost").Split('|').Where(x=>!string.IsNullOrEmpty(x)).ToList().ConvertAll(x => ItemBasicInfo.Parse(x));
            RewardItems = data.GetString("Reward").Split('|').Where(x=>!string.IsNullOrEmpty(x)).ToList().ConvertAll(x => ItemBasicInfo.Parse(x));
        }
    }
}

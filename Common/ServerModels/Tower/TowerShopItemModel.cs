using DataProperty;
using EnumerateUtility;

namespace ServerModels
{
    public class TowerShopItemModel
    {
        public int Id { get; private set; }
        public TowerShopItemType Type { get; private set; }
        public int Weight { get; private set; }
        public int QualityMin { get; private set; }
        public int QualityMax { get; private set; }

        public Data Data { get; private set; }

        public TowerShopItemModel(Data data)
        {
            this.Data = data;
            Id = data.ID;
            Type = (TowerShopItemType)data.GetInt("Type");
            Weight = data.GetInt("Weight");
            QualityMin = data.GetInt("QualityMin");
            QualityMax = data.GetInt("QualityMax");
        }
    }


    public class IslandChallengeShopItemModel : TowerShopItemModel
    {
        public IslandChallengeShopItemModel(Data data) : base(data)
        {
        }
    }

}

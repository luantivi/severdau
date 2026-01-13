using DataProperty;

namespace ServerModels.WishLantern
{
    public class WishLanternItemModel
    {
        public int Id => Data.ID;
        public int Period { get; }
        public int Weight { get; }
        public string Reward => Data.GetString("Reward");

        public Data Data { get; }

        public WishLanternItemModel(Data data)
        {
            Data = data;
            Period = data.GetInt("Period");
            Weight = data.GetInt("Weight");
        }
    }

    public class WishLanternBoxItemModel
    {
        public int Id => Data.ID;
        public int Period { get; }
        public int Index { get; }
        public string Reward => Data.GetString("Reward");

        public Data Data { get; }

        public WishLanternBoxItemModel(Data data)
        {
            Data = data;
            Period = data.GetInt("Period");
            Index = data.GetInt("Index");
        }
    }

    public class WishLanternCostModel
    {
        public int Id { get; }
        public int Diamond { get; }
        public int Ratio { get; }

        public WishLanternCostModel(Data data)
        {
            Id = data.ID;
            Diamond = data.GetInt("Diamond");
            Ratio = data.GetInt("Ratio");
        }
    }
}

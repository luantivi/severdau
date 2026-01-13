using DataProperty;

namespace ServerModels
{
    public class ShopItemModel
    {
        public int Id { get; protected set; }
        public int ItemId { get; protected set; }
        public int Type { get; protected set; }
        public int Num { get; protected set; }
        public int MaxBuyNum { get; protected set; }
        public int CurrencyType { get; protected set; }
        public int Price { get; protected set; }
        public int MinLevel { get; protected set; }
        public int MaxLevel { get; protected set; }

        public void BindData(Data data)
        {
            Id = data.ID;
            ItemId = data.GetInt("ItemId");
            Num = data.GetInt("Num");
            CurrencyType = data.GetInt("Currency");
            Price = data.GetInt("Price");
            MinLevel = data.GetInt("MinLevel");
            MaxLevel = data.GetInt("MaxLevel");
            MaxBuyNum = data.GetInt("Max") <= 0 ? 1 : data.GetInt("Max");
            Type = data.GetInt("Type") <= 0 ? 1 : data.GetInt("Type");
        }
    }
}

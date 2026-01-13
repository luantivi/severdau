using DataProperty;

namespace ServerModels
{
    public class IslandHighBuyModel
    {
        public int Id { get; private set; }
        public int Weight { get; private set; }
        public int ItemId { get; private set; }
        public int Count { get; private set; }

        public IslandHighBuyModel(Data data)
        {
            Init(data);
        }

        private void Init(Data data)
        {
            Id = data.ID;
            ItemId = data.GetInt("ItemId");
            Count = data.GetInt("Count");
            Weight = data.GetInt("Weight");
        }
    }
}

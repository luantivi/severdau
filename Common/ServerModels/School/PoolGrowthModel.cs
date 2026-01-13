using DataProperty;

namespace ServerModels
{
    public class PoolGrowthModel
    {
        public int Id { get; }
        public float Growth { get; }
        public ItemBasicInfo CostItem { get; }

        public PoolGrowthModel(Data data)
        {
            Id = data.ID;
            Growth = data.GetFloat("Growth");
            CostItem = ItemBasicInfo.Parse(data.GetString("CostItem"));
        }
    }
}

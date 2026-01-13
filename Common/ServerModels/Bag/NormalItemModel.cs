using DataProperty;

namespace ServerModels
{
    public class NormalItemModel
    {
        public int Id { get; set; }
        public int TypeId { get; set; }

        public int Discount { get; set; }

        public bool AllowResolve { get; set; }

        public Data Data { get; set; }
    }
}

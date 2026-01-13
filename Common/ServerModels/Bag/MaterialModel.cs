using DataProperty;

namespace ServerModels
{
    public class MaterialModel
    {
        public int Id { get; set; }
        public int TypeId { get; set; }
        public int GoldCost { get; set; }//合成消耗
        public Data Data { get; set; }
    }

}

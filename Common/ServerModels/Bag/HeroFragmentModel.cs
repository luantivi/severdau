using DataProperty;
using EnumerateUtility;

namespace ServerModels
{
    public class HeroFragmentModel
    {
        public int Id { get; set; }
        public int TypeId { get; set; }
        public  MainType MainType { get; set; }
        //public int HeroToNum { get; set; }
        public Data Data { get; set; }
    }

    public class XuanyuWeightBySecretModel
    {
        public int Min { get; set; }
        public int Max { get; set; }
        public int DropType { get; set; }
        public Data Data { get; set; }

        public string Rewards => Data.GetString("Reward");

        public XuanyuWeightBySecretModel(Data data)
        {
            Data = data;
            Min = data.GetInt("SecretMin");
            Max = data.GetInt("SecretMax");
            DropType = data.GetInt("DropType");
        }
    }
}

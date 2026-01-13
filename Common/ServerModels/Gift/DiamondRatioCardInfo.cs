using DataProperty;

namespace ServerModels
{
    public class DiamondRatioCardInfo
    {
        public  int Id { get; private set; }
        public int RechargeId { get; private set; }
        public int Ratio { get; private set; }

        public DiamondRatioCardInfo(Data data)
        {
            Id = data.ID;
            RechargeId = data.GetInt("RechargeId");
            Ratio = data.GetInt("Ratio");
        }
    }
}
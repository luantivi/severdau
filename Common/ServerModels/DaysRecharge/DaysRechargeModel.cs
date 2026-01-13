using DataProperty;

namespace ServerModels
{
    public class DaysRechargeModel
    {
        public int Id { get; set; }
        public int Period { get; set; }
        public int GiftId { get; set; }
        public int LastGiftId { get; set; }

        public DaysRechargeModel(Data data)
        {
            Id = data.ID;
            Period = data.GetInt("Period");
            GiftId = data.GetInt("GiftId");
            LastGiftId = data.GetInt("LastGiftId");
        }
    }
}

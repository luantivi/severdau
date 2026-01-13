using DataProperty;

namespace ServerModels
{
    public class RechargeRebateModel
    {
        public int Id { get; private set; }
        public string Account { get; private set; }
        public int Money { get; private set; }
        public Data Data { get; private set; }

        public RechargeRebateModel(Data data)
        {
            Data = data;
            Id = data.ID;
            Account = data.GetString("Account");
            Money = data.GetInt("Money");
        }
    }
}

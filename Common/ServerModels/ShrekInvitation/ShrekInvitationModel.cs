using CommonUtility;
using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class ShrekInvitationModel
    {
        public int Id { get; private set; }
        public int Days { get; private set; }
        public string BasicRewards { get; private set; }
        public string ExpressRewards { get; private set; }
        private string[] costCoin;
        public string[] CostCoin { get { return costCoin; } }
        public int CountDownTime { get; private set; }

        public ShrekInvitationModel(Data data)
        {
            Id = data.ID;
            Days = data.GetInt("Days");
            BasicRewards = data.GetString("BasicRewards");
            ExpressRewards = data.GetString("ExpressRewards");
            string costCoinStr = data.GetString("CostCoin");
            costCoin = StringSplit.GetArray(":", costCoinStr);
            if (costCoin.Length < 3)
            {
                Logger.Log.Warn($"costCoin param count {costCoin.Length} error");
            }
            CountDownTime = data.GetInt("CountDownTime");
        }
    }
}

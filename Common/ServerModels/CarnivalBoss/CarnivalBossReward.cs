using CommonUtility;
using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class CarnivalBossReward
    {
        public int Id { get; private set; }       
        private Dictionary<int, string> rewardList;
        public Dictionary<int, string> RewardList { get { return rewardList; } }

        public CarnivalBossReward(Data data)
        {
            Id = data.ID;
            rewardList = new Dictionary<int, string>();
            string degree = data.GetString("Degree");
            string reward = data.GetString("Reward");
            string[] degreeArr = StringSplit.GetArray("|", degree);
            string[] rewardArr = StringSplit.GetArray("|", reward);
            int count = Math.Min(degreeArr.Length, rewardArr.Length);           
            for (int i = 0; i < count; i++)
            {
                rewardList.Add(int.Parse(degreeArr[i]), rewardArr[i]);
            }
        }
    }
}

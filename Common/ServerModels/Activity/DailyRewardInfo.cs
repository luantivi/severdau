using DataProperty;
using EnumerateUtility;
using EnumerateUtility.Activity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class DailyRewardInfo
    {
        public int Id { get; set; }
        public int Day { get; set; }
        Dictionary<int, string> Rewards = new Dictionary<int, string>();

        public DailyRewardInfo(Data data)
        {
            Id = data.ID;
            Day = data.GetInt("Day");
            for (int i = 1; i <= 3; i++)
            {
                Rewards.Add(i, data.GetString("Reward" + i));
            }
        }

        public string GetReward(int num)
        {
            string reward;
            Rewards.TryGetValue(num, out reward);
            return reward;
        }
    }
}

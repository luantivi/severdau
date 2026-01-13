using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class ThemeBossReward
    {       
        public int Id { get; private set; }
        public int Period { get; private set; }
        public Dictionary<int, string> RewardList;

        public ThemeBossReward(Data data, int period, Dictionary<int, string> rewards)
        {
            Id = data.ID;
            Period = period;
            RewardList = new Dictionary<int, string>();
            foreach (var item in rewards)
            {
                RewardList.Add(item.Key, item.Value);
            }
        }
    }

    public class ThemeBossBuffTime
    {
        public int Id { get; private set; }
        //public int Period { get; private set; }
        public DateTime StartTime { get; private set; }
        public DateTime EndTime { get; private set; }

        public ThemeBossBuffTime(Data data)
        {
            Id = data.ID;
            //Period = data.GetInt("Period");
            StartTime = DateTime.Parse(data.GetString("StartTime"));
            EndTime = DateTime.Parse(data.GetString("EndTime"));
        }
    }  
}

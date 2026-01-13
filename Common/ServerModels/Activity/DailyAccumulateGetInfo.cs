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
    public class DailyAccumulateGetInfo
    {
        public int Id { get; set; }
        public int Day { get; set; }
        public string Reward { get; set; }


        public DailyAccumulateGetInfo(Data data)
        {
            Id = data.ID;
            Day = data.GetInt("Day");
            Reward = data.GetString("Reward");
        }
    }
}

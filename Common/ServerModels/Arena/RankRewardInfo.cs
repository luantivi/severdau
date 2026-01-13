using CommonUtility;
using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class RankRewardInfo
    {
        public int Id { get; set; }
        public int RankMin { get; set; }
        public int RankMax { get; set; }
        public int EmailId { get; set; }
        public string Rewards { get; set; }
        public int Period { get; set; }

        public RankRewardInfo()
        {

        }

        public RankRewardInfo(Data data)
        {
            Id = data.ID;
            string rank = data.GetString("Rank");
            string[] rankArr = StringSplit.GetArray(":", rank);
            RankMin = int.Parse(rankArr[0]);
            RankMax = int.Parse(rankArr[1]);
            Rewards = data.GetString("Rewards");
            EmailId = data.GetInt("EmailId");
            Period = data.GetInt("Period");
        }
    }
}

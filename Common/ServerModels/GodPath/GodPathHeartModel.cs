using CommonUtility;
using DataProperty;
using EnumerateUtility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class GodPathHeartMode
    {
        public int Id { get; set; }
        public int Interval { get; set; }
      
        public Dictionary<int, int> CostRatio = new Dictionary<int, int>();
        public int totalRatio { get; set; }

        public GodPathHeartMode(Data data)
        {
            Id = data.ID;

            Interval = data.GetInt("Interval");

            string ratioString = data.GetString("Rewards");
            totalRatio = AddRatio(CostRatio, ratioString);

        }

        private int AddRatio(Dictionary<int, int> ratio, string ratioString)
        {
            int total = 0;
            ratio.Clear();
            if (!string.IsNullOrEmpty(ratioString))
            {
                string[] ratioArray = CommonUtility.StringSplit.GetArray("||", ratioString);
                foreach (var ratioItem in ratioArray)
                {
                    string[] score = CommonUtility.StringSplit.GetArray(":", ratioItem);
                    int key = int.Parse(score[0]);
                    int value = int.Parse(score[1]);
                    ratio[key] = total;
                    total += value;
                }
            }
            return total;
        }


        public int GeDrawReward()
        {
            int quelity = 0;
            int rand = NewRAND.Next(1, totalRatio);
            foreach (var item in CostRatio)
            {
                if (rand >= item.Value)
                {
                    quelity = item.Key;
                }
                else
                {
                    break;
                }
            }

            return quelity;
        }
    }
}

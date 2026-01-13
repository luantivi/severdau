using CommonUtility;
using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels.Travel
{
    public class TravelEventModel
    {
        public int Num { get; set; }

        public int EventTime { get; set; }


        private Dictionary<int, int> ratios = new Dictionary<int, int>();
        private int totalRatio { get; set; }

        public TravelEventModel(Data data)
        {
            Num = data.ID;
            EventTime = data.GetInt("eventTime");
            totalRatio = AddRatio(ratios, data.GetString("eventRatio"), "|", ":");
        }
        private int AddRatio(Dictionary<int, int> ratio, string ratioString, string split1, string split2)
        {
            int total = 0;
            ratio.Clear();
            if (!string.IsNullOrEmpty(ratioString))
            {
                string[] ratioArray = StringSplit.GetArray(split1, ratioString);
                foreach (var ratioItem in ratioArray)
                {
                    string[] score = StringSplit.GetArray(split2, ratioItem);
                    int key = int.Parse(score[0]);
                    int value = int.Parse(score[1]);
                    ratio[key] = total;
                    total += value;
                }
            }
            return total;
        }

        public int GetEventId()
        {
            int eventId = 0;
            if (totalRatio > 0)
            {
                int rand = RAND.Range(1, totalRatio);
                foreach (var ratio in ratios)
                {
                    if (rand > ratio.Value)
                    {
                        eventId = ratio.Key;
                    }
                    else
                    {
                        break;
                    }
                }
            }
            return eventId;
        }
    }
}

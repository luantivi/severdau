using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{

    public class CrossSeasonInfo
    {
        public int Id { get; set; }
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public DateTime PreliminaryStart { get; set; }
        public DateTime PreliminaryEnd { get; set; }
        public DateTime FinalsStart { get; set; }
        public DateTime FinalsEnd { get; set; }
        public int ActiveNum { get; set; }
        public string ActiveReward { get; set; }
        public string PreliminaryReward { get; set; }

        public DateTime Battle64Start { get; set; }
        public DateTime Battle32Start { get; set; }
        public DateTime Battle16Start { get; set; }
        public DateTime Battle8Start { get; set; }
        public DateTime Battle4Start { get; set; }
        public DateTime Battle2Start { get; set; }

        public CrossSeasonInfo(Data data)
        {
            Id = data.ID;
            Start = DateTime.Parse(data.GetString("Start"));
            End = DateTime.Parse(data.GetString("End"));
            PreliminaryStart = DateTime.Parse(data.GetString("PreliminaryStart"));
            PreliminaryEnd = DateTime.Parse(data.GetString("PreliminaryEnd"));
            FinalsStart = DateTime.Parse(data.GetString("FinalsStart"));
            FinalsEnd = DateTime.Parse(data.GetString("FinalsEnd"));

            ActiveNum = data.GetInt("ActiveNum");
            ActiveReward = data.GetString("ActiveReward");
            PreliminaryReward = data.GetString("PreliminaryReward");


            Battle64Start = DateTime.Parse(data.GetString("Battle64Start"));
            Battle32Start = DateTime.Parse(data.GetString("Battle32Start"));
            Battle16Start = DateTime.Parse(data.GetString("Battle16Start"));
            Battle8Start = DateTime.Parse(data.GetString("Battle8Start"));
            Battle4Start = DateTime.Parse(data.GetString("Battle4Start"));
            Battle2Start = DateTime.Parse(data.GetString("Battle2Start"));
        }

    }
}

using CommonUtility;
using DataProperty;
using System;
using System.Collections.Generic;

namespace ServerModels
{
    public class SoulRingAbsorbTimeModel
    {
        public int Id { get; set; }
        public int MaxYear { get; set; }
        public int MinYear { get; set; }
        
        public TimeSpan AbsorbTime { get; set; }

        public SoulRingAbsorbTimeModel(Data data)
        {
            Id = data.ID;
            MinYear = data.GetInt("Min");
            MaxYear = data.GetInt("Max");

            int sec = data.GetInt("AbsorbTime");
            AbsorbTime = new TimeSpan(0,0,sec);
        }
    }

   
}

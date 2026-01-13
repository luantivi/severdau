using DataProperty;
using EnumerateUtility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class CampStarModel
    {     
        public int Level { get; set; }
        public int TitleLevel { get; set; }
        public Dictionary<int, int> AttrList { get; set; }
        public int CostType { get; set; }
        public int CostItemId { get; set; }
        public int CostNum { get; set; }
        public int Fee { get; set; }
        public int Rate { get; set; }

    }

    public class CampBlessingModel
    {
        public int MinGrowth { get; private set; }
        public int MaxGrowth { get; private set; }
        public int MaxCount { get; private set; }
        public int TotalLevel { get; private set; }
        public int SkipLevel { get; private set; }

        public CampBlessingModel(Data data)
        {
            MinGrowth = data.GetInt("MinGrowth");
            MaxGrowth = data.GetInt("MaxGrowth");
            MaxCount = data.GetInt("MaxCount");
            TotalLevel = data.GetInt("TotalLevel");
            SkipLevel = data.GetInt("SkipLevel");
        }
    }
}

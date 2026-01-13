using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class DrawHeroQualityModel
    {
        public int Quality { get; set; }

        public int TotalRatio { get; set; }

        public Dictionary<int, int> HeroRatioLsit = new Dictionary<int, int>();

        public void Add(int heroId, int ratio)
        {
            HeroRatioLsit[heroId] = TotalRatio;
            TotalRatio += ratio;
        }

        public int Get(int heroId)
        {
            int ratio;
            HeroRatioLsit.TryGetValue(heroId, out ratio);
            return ratio;
        }

    }
}

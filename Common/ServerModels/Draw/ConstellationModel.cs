using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class ConstellationModel
    {
        public int Id { get; set; }

        public int TotalRatio { get; set; }


        public Dictionary<int, DrawStarModel> StarList = new Dictionary<int, DrawStarModel>();



        public void Add(DrawStarModel star)
        {
            star.Ratio = TotalRatio;
            StarList[star.Id] = star;
            TotalRatio += star.BaseRatio;
        }

    }
}

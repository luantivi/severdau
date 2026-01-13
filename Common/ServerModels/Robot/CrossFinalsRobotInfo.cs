using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class CrossFinalsRobotInfo : BaseRobotInfo
    {
        public int Team { get; set; }
        public int Index { get; set; }

        public int CrossLevel { get; set; }
        public int CrossStar { get; set; }

        public Dictionary<int, Dictionary<int, RobotHeroInfo>> HeroQueue = new Dictionary<int, Dictionary<int, RobotHeroInfo>>();

        public void AddHero(RobotHeroInfo hero, int posId, int queue)
        {
            Dictionary<int, RobotHeroInfo> dic;
            if (HeroQueue.TryGetValue(queue,out dic))
            {
                dic[posId] = hero;
            }
            else
            {
                dic = new Dictionary<int, RobotHeroInfo>();
                dic[posId] = hero;
                HeroQueue[queue] = dic;
            }
        }
    }
}

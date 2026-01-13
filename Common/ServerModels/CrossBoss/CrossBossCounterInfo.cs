using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class CrossBossCounterInfo
    {
        public int Score { get; set; }
        public int PassReward { get; set; }

        public int HiddenWeaponNum { get; set; }
        public int HiddenWeaponRingNum { get; set; }
        public int HiddenWeaponGet { get; set; }

        public List<int> HiddenWeaponNumRewards = new List<int>();

        public int BlessingNum { get; set; }
        public int BlessingMultiple { get; set; }

        public List<int> ItemList = new List<int>();
        public int SeaTreasureNum { get; set; }
        public List<int> SeaTreasureNumRewards = new List<int>();
    }
}

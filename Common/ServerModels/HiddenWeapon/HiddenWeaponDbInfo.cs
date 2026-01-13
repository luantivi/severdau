using System.Collections.Generic;

namespace ServerModels
{
    public class HiddenWeaponDbInfo : DBItemInfo
    {
        public int EquipHeroId { get; set; }
        public int Star { get; set; }
        public int Level { get; set; }
        public bool NeedStar { get; set; }
        public List<int> WashList { get; set; }

        public HiddenWeaponDbInfo Clone()
        {
            HiddenWeaponDbInfo info = new HiddenWeaponDbInfo()
            {
                EquipHeroId = EquipHeroId,
                Star = Star,
                Level = Level,
                NeedStar = NeedStar
            };
            info.WashList = new List<int>();
            if (WashList != null && WashList.Count > 0)
            {
                info.WashList.AddRange(WashList);
            }
            return info;
        }
    }
}

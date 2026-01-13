using System.Collections.Generic;

namespace ServerModels
{
    public class BattleSoulRingInfo
    {
        public int Pos { get; private set; }
        public int Level { get; private set; }
        public int Year { get; private set; }
        public int SpecId { get; private set; }
        public int ElementId { get; private set; }

        public BattleSoulRingInfo(int pos, int level, int year, int specId, int elementId)
        {
            Pos = pos;
            Level = level;
            Year = year;
            SpecId = specId;
            ElementId = elementId;
        }
    }

    public class BattleSoulBoneInfo
    {
        public int Id { get; private set; }
        public List<int> SpecList { get; private set; }

        public BattleSoulBoneInfo(int id, List<int> specList)
        {
            Id = id;
            SpecList = specList;
        }
    }

    public class BattleHiddenWeaponInfo
    {
        public int Id { get; private set; }
        public int Star { get; private set; }

        public BattleHiddenWeaponInfo(int id, int star)
        {
            Id = id;
            Star = star;
        }
    }
}

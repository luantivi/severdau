using EnumerateUtility;
using System.Collections.Generic;

namespace ServerModels
{
    public abstract class DBItemInfo
    {
        public ulong Uid { get; set; }

        public int OwnerUid { get; set; }

        public int PileNum { get; set; }

        public int TypeId { get; set; }

        public int GenerateTime { get; set; }
    }

    public class ItemInfo : DBItemInfo
    {
        public int ActivateState { get; set; }

        public EquipIndexType EquipIndexType { get; set; }//装备类型
    }

    public class ChatFrameInfo : DBItemInfo
    {
        public int ActivateState { get; set; }

        public int NewObtain { get; set; }
    }

    public class FaceFrameInfo : DBItemInfo
    {
        public int ActivateState { get; set; }
    }

    public class FashionInfo : DBItemInfo
    {
        public int ActivateState { get; set; }
    }

    public class HeroFragmentInfo : DBItemInfo
    {
    }

    //魂环
    public class SoulRingInfo : DBItemInfo
    {
        public int Level { get; set; }
        public int Year { get; set; }
        public int EquipHeroId { get; set; }
        public int AbsorbState { get; set; }
        public int Position { get; set; }
        public int Element { get; set; }

        public Dictionary<int, int> AdditionalNatures = new Dictionary<int, int>();

        public SoulRingInfo Clone()
        {
            SoulRingInfo info = new SoulRingInfo()
            {
                Level = Level,
                Year = Year,
                EquipHeroId = EquipHeroId,
                AbsorbState = AbsorbState,
                Position = Position,
                Element = Element
            };
            foreach (var nature in AdditionalNatures)
            {
                info.AdditionalNatures.Add(nature.Key, nature.Value);
            }
            return info;
        }
    }

    public class EquipmentInfo : DBItemInfo
    {
        public int EquipHeroId { get; set; }

        public EquipmentInfo Clone()
        {
            EquipmentInfo info = new EquipmentInfo()
            {
                EquipHeroId = EquipHeroId
            };
            return info;
        }
    }

}

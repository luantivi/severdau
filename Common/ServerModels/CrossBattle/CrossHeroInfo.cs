using System.Collections.Generic;

namespace ServerModels
{
    public class CrossHeroInfo
    {
        public int Id { get; set; }
        public int Level { get; set; }
        /// <summary>
        /// 进阶等级
        /// </summary>
        public int StepsLevel { get; set; }
        public int TitleLevel { get; set; }
        public int SoulSkillLevel { get; set; }
        public int GodType { get; set; }
        public int QueueNum { get; set; }
        public int PositionNum { get; set; }

        public int Power { get; set; }

        public int ComboPower { get; set; }

        public List<CrossHeroSoulRing> SoulRings = new List<CrossHeroSoulRing>();

        public List<CrossHeroSoulBone> SoulBones = new List<CrossHeroSoulBone>();

        public List<CrossHeroEquipment> Equipment = new List<CrossHeroEquipment>();

        public CrossHeroHiddenWeapon HiddenWeapon = new CrossHeroHiddenWeapon();

    }

    public class CrossHeroSoulRing
    {
        public int Id { get; set; }
        public int Pos { get; set; }
        public int Year { get; set; }
        public int Element { get; set; }
    }

    public class CrossHeroSoulBone
    {
        public int Id { get; set; }
        public int Prefix { get; set; }


        public List<int> SpecIds = new List<int>();
        public int Score { get; set; }

        public int EquipedHeroId { get; set; }
        public int PartType { get; set; }
        public int AnimalType { get; set; }
        public int Quality { get; set; }

        public int MainNatureType { get; set; }
        public int MainNatureValue { get; set; }

        public int AdditionType1 { get; set; }
        public int AdditionValue1 { get; set; }
        public int AdditionType2 { get; set; }
        public int AdditionValue2 { get; set; }
        public int AdditionType3 { get; set; }
        public int AdditionValue3 { get; set; }
    }

    public class CrossHeroEquipment
    {
        public int Id { get; set; }
        public int Level { get; set; }


        public int EquipedHeroId { get; set; }
        public int PartType { get; set; }
        public int Score { get; set; }
        public int JewelTypeId { get; set; }

        public List<CrossHeroEquipmentInjection> Injections = new List<CrossHeroEquipmentInjection>();
    }

    public class CrossHeroEquipmentInjection
    {
        public int NatureType { get; set; }
        public int NatureValue { get; set; }
        public int InjectionSlot { get; set; }
    }

    public class CrossHeroHiddenWeapon
    {
        public int Id { get; set; }
        public int Level{ get; set; }
        public int Star{ get; set; }

        public List<int> WashList = new List<int>();
    }

}

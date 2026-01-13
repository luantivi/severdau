using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Runtime.Serialization;
using System.Text;

namespace ServerModels
{
    [DataContract]
    public class SoulBone:IEquatable<SoulBone>,IComparable
    {
        [DataMember(Order = 0, IsRequired = true)]
        private ulong uid;
        [DataMember(Order = 1, IsRequired = true)]
        private int ownerId;
        [DataMember(Order = 2, IsRequired = true)]
        private int typeId;
        [DataMember(Order = 3, IsRequired = true)]
        private int equipedHeroId;// <=0 时说明没有在身上
        [DataMember(Order = 4, IsRequired = true)]
        private int partType;
        [DataMember(Order = 5, IsRequired = true)]
        private int animalType;
        [DataMember(Order = 6, IsRequired = true)]
        private int quality;
        [DataMember(Order = 7, IsRequired = true)]
        private int prefix;
        [DataMember(Order = 8, IsRequired = true)]
        private int mainNatureType;
        [DataMember(Order = 9, IsRequired = true)]
        private int mainNatureValue;
        [DataMember(Order = 10, IsRequired = true)]
        private int additionType1;
        [DataMember(Order = 11, IsRequired = true)]
        private int additionValue1;
        [DataMember(Order = 12, IsRequired = true)]
        private int additionType2;
        [DataMember(Order = 13, IsRequired = true)]
        private int additionValue2;
        [DataMember(Order = 14, IsRequired = true)]
        private int additionType3;
        [DataMember(Order = 15, IsRequired = true)]
        private int additionValue3;
        [DataMember(Order = 16, IsRequired = true)]
        private int specId1;
        [DataMember(Order = 17, IsRequired = true)]
        private int specId2;
        [DataMember(Order = 18, IsRequired = true)]
        private int specId3;
        [DataMember(Order = 19, IsRequired = true)]
        private int specId4;

        public SoulBone()
        {
        }

        public override string ToString()
        {
            StringBuilder builder = new StringBuilder();
            builder.Append("animal_" + animalType);
            builder.Append(":part_" + partType);
            builder.Append(":main_" + partType);
            builder.Append(":attr1_" + AdditionValue1);
            builder.Append(":attr2_" + AdditionValue2);
            builder.Append(":attr3_" + AdditionValue3);
            builder.Append(":spec1_" + specId1);
            builder.Append(":spec2_" + specId2);
            builder.Append(":spec3_" + specId3);
            builder.Append(":spec4_" + specId4);
            return builder.ToString();
        }

        public SoulBone(SoulBoneInfo info)
        {
            equipedHeroId = -1;
            partType = info.PartType;
            animalType = info.AnimalType;
            quality = info.MainNature.Quality;
            prefix = info.PrefixId;
            mainNatureType = info.MainNature.NatureType;
            mainNatureValue = info.MainNature.Value;
            if (info.Natures.Count == 1)
            {
                additionType1 = info.Natures[1].NatureType;
                additionValue1 = info.Natures[1].Value;
            }
            else if (info.Natures.Count == 2)
            {
                additionType1 = info.Natures[1].NatureType;
                additionValue1 = info.Natures[1].Value;
                additionType2 = info.Natures[2].NatureType;
                additionValue2 = info.Natures[2].Value;
            }
            else if(info.Natures.Count == 3)
            {
                additionType1 = info.Natures[1].NatureType;
                additionValue1 = info.Natures[1].Value;
                additionType2 = info.Natures[2].NatureType;
                additionValue2 = info.Natures[2].Value;
                AdditionType3 = info.Natures[3].NatureType;
                AdditionValue3 = info.Natures[3].Value;
            }

            if (info.SpecSkills.Count > 0)
            {
                specId1 = info.SpecSkills[0];
            }
            if (info.SpecSkills.Count > 1)
            {
                specId2 = info.SpecSkills[1];
            }
            if (info.SpecSkills.Count > 2)
            {
                specId3 = info.SpecSkills[2];
            }
            if (info.SpecSkills.Count > 3)
            {
                specId4 = info.SpecSkills[3];
            }
        }
        public ulong Uid
        {
            get
            {
                return uid;
            }

            set
            {
                uid = value;
            }
        }

        public int OwnerId
        {
            get
            {
                return ownerId;
            }

            set
            {
                ownerId = value;
            }
        }

        public int EquipedHeroId
        {
            get
            {
                return equipedHeroId;
            }

            set
            {
                equipedHeroId = value;
            }
        }

        public int PartType
        {
            get
            {
                return partType;
            }

            set
            {
                partType = value;
            }
        }

        public int AnimalType
        {
            get
            {
                return animalType;
            }

            set
            {
                animalType = value;
            }
        }

        public int Quality
        {
            get
            {
                return quality;
            }

            set
            {
                quality = value;
            }
        }

        public int Prefix
        {
            get
            {
                return prefix;
            }

            set
            {
                prefix = value;
            }
        }

        public int MainNatureType
        {
            get
            {
                return mainNatureType;
            }

            set
            {
                mainNatureType = value;
            }
        }

        public int MainNatureValue
        {
            get
            {
                return mainNatureValue;
            }

            set
            {
                mainNatureValue = value;
            }
        }

        public int AdditionType1
        {
            get
            {
                return additionType1;
            }

            set
            {
                additionType1 = value;
            }
        }

        public int AdditionValue1
        {
            get
            {
                return additionValue1;
            }

            set
            {
                additionValue1 = value;
            }
        }

        public int AdditionType2
        {
            get
            {
                return additionType2;
            }

            set
            {
                additionType2 = value;
            }
        }

        public int AdditionValue2
        {
            get
            {
                return additionValue2;
            }

            set
            {
                additionValue2 = value;
            }
        }

        public int AdditionType3
        {
            get
            {
                return additionType3;
            }

            set
            {
                additionType3 = value;
            }
        }

        public int AdditionValue3
        {
            get
            {
                return additionValue3;
            }

            set
            {
                additionValue3 = value;
            }
        }

        public int SpecId1
        {
            get { return specId1; }
            set { specId1 = value; }
        }
        public int SpecId2
        {
            get { return specId2; }
            set { specId2 = value; }
        }
        public int SpecId3
        {
            get { return specId3; }
            set { specId3 = value; }
        }

        public int SpecId4
        {
            get { return specId4; }
            set { specId4 = value; }
        }

        public int TypeId
        {
            get
            {
                return typeId;
            }

            set
            {
                typeId = value;
            }
        }

        public bool SelfCheck()
        {
            if (partType <1 || partType >6)
            {
                return false;
            }
            if (animalType < 1)
            {
                return false;
            }
            if (quality < 0)
            {
                return false;
            }

            return true;
        }

        public bool Equals(SoulBone other)
        {
            bool equal = true;
            if (this.Uid != other.Uid)
            {
                return false;
            }
            return equal;
        }

        public SoulBone Clone()
        {
            SoulBone bone = new SoulBone();
            bone.Uid = Uid;
            bone.OwnerId = OwnerId;
            bone.TypeId = TypeId;
            bone.EquipedHeroId = EquipedHeroId;
            bone.PartType = PartType;
            bone.AnimalType = AnimalType;
            bone.Quality = Quality;
            bone.Prefix = Prefix;
            bone.MainNatureType = MainNatureType;
            bone.MainNatureValue = MainNatureValue;
            bone.AdditionType1 = AdditionType1;
            bone.AdditionType2 = AdditionType2;
            bone.AdditionType3 = AdditionType3;
            bone.AdditionValue1 = AdditionValue1;
            bone.AdditionValue2 = AdditionValue2;
            bone.AdditionValue3 = AdditionValue3;
            bone.specId1 = specId1;
            bone.specId2 = specId2;
            bone.specId3 = specId3;
            bone.specId4 = specId4;
            return bone;
        }

        public int CompareTo(object obj)
        {
            SoulBone bone = (SoulBone)obj;
            return prefix.CompareTo(bone.prefix);
        }

        public List<int> GetSpecList()
        {
            List<int> ids = new List<int>();
            if(specId1>0)
                ids.Add(specId1);
            if (specId2 > 0)
                ids.Add(specId2);
            if (specId3 > 0)
                ids.Add(specId3);
            if (specId4 > 0)
                ids.Add(specId4);
            return ids;
        }

        public int GetSpecId(int index)
        {
            switch (index)
            {
                case 1: return specId1;
                case 2: return specId2;
                case 3: return specId3;
                case 4: return specId4;
            }
            return 0;
        }

        public void UpdateSpecId(List<int> specList)
        {
            for (int i = 0; i < specList.Count; i++)
            {
                UpdateSpecId(i + 1, specList[i]);
            }
        }

        public void UpdateSpecId(int index, int specId)
        {
            switch (index)
            {
                case 1: specId1 = specId;break;
                case 2: specId2 = specId;break;
                case 3: specId3 = specId;break;
                case 4: specId4 = specId;break;
            }
        }
    }
}

using CommonUtility;
using EnumerateUtility;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace ServerModels
{
    public class ItemBasicInfo
    {
        public readonly static int SoulBoneFixAttrCount = 3;

        private static string[] itemSplit = new string[] { ":" };
        private static string[] itemAndAttrSplit = new string[] { "@" };

        private int rewardType = 0;
        private int id = 0;
        private int num = 0;

        public int RewardType
        {
            get { return this.rewardType; }
        }

        public int Id
        {
            get { return this.id; }
        }

        public int Num
        {
            get { return this.num; }
            set { this.num = value; }
        }

        public List<string> Attrs = new List<string>();


        public ItemBasicInfo() { }

        public ItemBasicInfo(ItemBasicInfo other)
        {
            this.rewardType = other.rewardType;
            this.id = other.id;
            this.num = other.num;
            Attrs.AddRange(other.Attrs);
        }

        public ItemBasicInfo(int rewardType, int id, int num, params string[] attrs)
        {
            this.rewardType = rewardType;
            this.id = id;
            this.num = num;
   
            if (attrs != null)
            {
                this.Attrs = new List<string>(attrs);
            }
        }

        public static int GetParamCount(RewardType type)
        {
            switch (type)
            {
                case EnumerateUtility.RewardType.SoulBone:
                    return 7;
                case EnumerateUtility.RewardType.SoulRing:
                    return 1;
                case EnumerateUtility.RewardType.Currencies:
                case EnumerateUtility.RewardType.Equip:
                case EnumerateUtility.RewardType.NormalItem:
                case EnumerateUtility.RewardType.Hero:
                    break;
            }
            return 0;
        }

        public bool IsNeedFixSoulBone()
        {
            return rewardType == (int) EnumerateUtility.RewardType.SoulBone && Attrs.Count <= SoulBoneFixAttrCount;
        }

        public int GetSoulBoneMainValue()
        {
            if (!CheckParamCount()) return 0;

            return int.Parse(Attrs[2]);
        }

        public bool CheckParamCount()
        {
            int count = GetParamCount((RewardType)rewardType);
            if (Attrs == null && count == 0 || Attrs.Count == count)
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// typid:rewardType:num@attr1:attr2:attr3:attr4
        /// </summary>
        /// <param name="itemStr"></param>
        public static ItemBasicInfo Parse(string itemStr)
        {
            ItemBasicInfo tempInfo = new ItemBasicInfo();
            string[] itemAndAtt = itemStr.Split(itemAndAttrSplit, StringSplitOptions.RemoveEmptyEntries);

            if (!tempInfo.ParseItem(itemAndAtt[0]))
            {
                return null;
            }

            if (itemAndAtt.Length == 2)
            {
                tempInfo.ParseArrr(itemAndAtt[1]);
            }

            return tempInfo;
        }

        public static ItemBasicInfo Parse(RewardDropItem dropItem)
        {
            ItemBasicInfo tempInfo = new ItemBasicInfo();
            tempInfo.id = dropItem.Id;
            tempInfo.rewardType = (int)dropItem.RewardType;
            tempInfo.num = dropItem.Num;
            if (dropItem.Probability > 0)
            {
                tempInfo.num = NewRAND.Next(dropItem.Num, dropItem.MaxNum);
            }
            return tempInfo;
        }

        public bool ParseItem(string itemStr)
        {
            string[] resource = itemStr.Split(itemSplit, StringSplitOptions.RemoveEmptyEntries);
            if (resource.Length != 3)
            {
                return false;
            }

            id = int.Parse(resource[0]);
            rewardType = int.Parse(resource[1]);
            num = int.Parse(resource[2]);

            return true;
        }

        public void ParseArrr(string itemStr)
        {
            string[] attrs = itemStr.Split(itemSplit, StringSplitOptions.RemoveEmptyEntries);
            List<string> realAttrs = new List<string>(attrs);
            this.Attrs = realAttrs;
 
        }

        public override string ToString()
        {
            //return $"{id}:{rewardType}:{num}@{attr1}:{attr2}:{attr3}:{attr4}";
            StringBuilder builder = new StringBuilder($"{id}:{rewardType}:{num}");
            if (Attrs.Count > 0)
            {
                builder.Append("@");
                foreach (var item in Attrs)
                {
                    builder.Append(item).Append(":");
                }
            }
            return builder.ToString().TrimEnd(':');
        }
    }
}

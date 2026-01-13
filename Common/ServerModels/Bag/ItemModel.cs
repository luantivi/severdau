using CommonUtility;
using DataProperty;
using EnumerateUtility;
using System;
using System.Collections.Generic;

namespace ServerModels
{
    public class ItemModel
    {
        public int Id { get; set; }
        public MainType MainType { get; set; }//主分类
        public int SubType { get; set; }//二级分类
        public int Quality { get; set; }//品质
        public int PileMax { get; set; }//堆叠上限(1 不可堆叠)
        public bool IsComposed { get; set; }//是否可合成
        public bool IsResolve { get; set; }//是否可分解
        public bool IsUsable { get; set; }//是否可以直接使用
        public bool IsSalable { get; set; }//是否可以出售
        public bool IsVisible { get; set; }//是否可见
        public int LevelLimit { get; set; }//使用等级限制
        public int UsableNum { get; set; }//单次可使用最大值
        public int LevelUpNum { get; set; }//装备强化石提升强化等级

        public Data Data { get; set; }

        public int NeedBagSpace(int num)
        {
            //不能堆叠则一个道具占据一个空间
            return PileMax == 1 ? num : 1;
        }
    }

    public class ItemUsingModel
    {
        public int Id { get; set; }
        public int Type { get; set; }
        public string Rewards { get; set; }

        public string SoulBoneReward { get { return Data.GetString("SoulBone"); } }//需要一定计算规则 所以未合并入rewards

        public Data Data { get; set; }

        public string SoulRingReward { get { return Data.GetString("SoulRing"); } }//魂环宝箱
    }

    public class ItemChooseBoxModel
    {
        public int Id { get; set; }

        public List<int> Grade = new List<int>();
    }

    public class ItemChooseBoxRewardModel
    {
        public int Id { get; set; }
        public int Count { get; set; }
        public List<string> Rewards = new List<string>();
    }

    //物品分解
    public class ItemResolveModel
    {
        public int Id { get; set; }
        //public int Result { get; set; }
        //public int Num { get; set; }
        //public int Currency { get; set; }
        //public int Price { get; set; }
        public Data Data { get; set; }
    }

    //物品合成及打造
    public class ItemForgeModel
    {
        public int Id { get; set; }
        public int Type { get; set; }//1代表合成，2代表打造
        public int Product { get; set; }
        public int Num { get; set; }

        public Dictionary<int, int> CostMeterial { get; set; }
        public Data Data { get; set; }
    }

    //物品二级分类
    public class ItemClassifyModel
    {
        public int Id { get; set; }
        public int MainType { get; set; }//主分类
        public Data Data { get; set; }
    }

    public class BagSpaceModel
    {
        public int Id { get; set; }
        public int Ticket { get; set; }
        public Data Data { get; set; }
    }

    public class ItemReceive
    {
        public int Id { get; set; }
        public int MainType { get; set; }
        public string Rewards { get; set; }
    }

    public class ItemExchangeRewardModel
    {
        public int Id { get; private set; }
        public int ActivityType { get; private set; }
        public int Period { get; private set; }
        public int CountLimit { get; private set; }
        public string CostItems { get; private set; }
        public string Reward { get; private set; }

        public ItemExchangeRewardModel(Data data)
        {
            Id = data.ID;
            ActivityType = data.GetInt("ActivityType");
            Period = data.GetInt("Period");
            CountLimit = data.GetInt("CountLimit");
            CostItems = data.GetString("CostItems");
            Reward = data.GetString("Reward");
        }
    }
}

using CommonUtility;
using DataProperty;
using ScriptInterfaces;
using ServerModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ScriptWrapper
{
    public class ShopWrapper : IShopWrapper
    {
        private class CardSelect
        {
            public int Id { get; set; }

            public int WeightCeiling { get; set; }

            public int WeightFloor { get; set; }

            public string Quality { get; set; }
        }

        //public int[] preWeight = new int[4] { 50, 35, 13, 2 };//不同品质卡牌的基本权重


        public List<int> GetShopCardList(Dictionary<int, ParamItem> unLockedCardList)
        {
            Dictionary<int, CardSelect> selectList = new Dictionary<int, CardSelect>();

            int count = 0;//计数
            int rand = 0;//抽卡随机数

            int id;
            float num;
            float needNum;
            string quality;
            bool isEquip;
            int weight;
            float numParam;

            //int listWeight = 0;//列表中权重累积值

            int tureWeight = 0;//单张卡计算后的有效权重
            int weightCeiling = 0;//单张卡权重区间上限
            int weightFloor = 0;//单张卡权重区间下限

            foreach (var item in unLockedCardList)//可抽取的卡牌按品质分类
            {
                id = item.Value.Id;
                num = (float)item.Value.Num;
                needNum = (float)item.Value.NeedNum;
                quality = item.Value.Quality;
                isEquip = item.Value.IsEquip;
                weight = item.Value.Weight;

                switch (quality)
                {
                    case "common":
                        tureWeight = weight + 50;
                        break;
                    case "rare":
                        tureWeight = weight + 35;
                        break;
                    case "epic":
                        tureWeight = weight + 13;
                        break;
                    case "legendary":
                        tureWeight = weight + 2;
                        break;
                    default:
                        tureWeight = weight;
                        break;
                }
                //tureWeight = weight + preWeight[quality];//单张卡牌有效权重初始化

                numParam = (needNum - num) / needNum;

                if (numParam < 0.1 && numParam > 0)//玩家卡牌越接近升级需求，越容易出现在商店中
                {
                    tureWeight += 15;
                }

                else if (numParam <= 0)//玩家卡牌超过升级上限越多，越不容易出现在商店中
                {
                    tureWeight += (int)(15 * numParam);
                }

                if (needNum == 0 & quality == "legendary")
                {
                    tureWeight += 100;
                }

                if (isEquip)//玩家出战卡牌较容易出现在商店中
                {
                    tureWeight += 10;
                }

                tureWeight = Math.Max(tureWeight, 1);//有效权重不小于0

                if (tureWeight != 0 && item.Value.LevelUpable)
                {
                    weightFloor = weightCeiling + 1;
                    weightCeiling = weightCeiling + tureWeight;

                    CardSelect cardSelect = new CardSelect();
                    cardSelect.Id = id;
                    cardSelect.WeightCeiling = weightCeiling;
                    cardSelect.WeightFloor = weightFloor;
                    cardSelect.Quality = quality;

                    selectList.Add(count, cardSelect);
                    count += 1;
                }
            }

            int countLegendary = 0;

            List<int> list = new List<int>();
            List<int> remove = new List<int>();
            if (selectList.Count() >= 3)
            {
                for (int i = 0; i < 3; i++)
                {
                    bool notFind = true;
                    while (notFind)
                    {
                        rand = NewRAND.Next(1, weightCeiling);
                        foreach (var item in selectList)
                        {
                            if (rand >= item.Value.WeightFloor && rand <= item.Value.WeightFloor)
                            {
                                if (item.Value.Quality == "legendary" && countLegendary >= 1)
                                {
                                    notFind = true;
                                    break;
                                }

                                list.Add(item.Value.Id);

                                if (item.Value.Quality == "legendary")
                                {
                                    countLegendary += 1;
                                }

                                remove.Add(item.Key);
                                notFind = false;
                                break;
                            }
                        }
                        if (!notFind)
                        {
                            foreach (var item in remove)
                            {
                                selectList.Remove(item);
                            }
                        }
                    }
                }
            }
            else
            {
                foreach (var item in selectList)
                {
                    list.Add(item.Value.Id);
                }
            }

            return list;
        }

        int[] cardsId = new int[] { 1000, 1001, 1002, 1003, 1005, 1007, 1008, 1009, 1010, 1011, 1012, 1013, 1014, 1015, 1016, 1017, 1018, 1019, 1020, 1021, 1022, 1023, 1024, 1025, 1026, 1027, 1028, 1029, 1030, 1031, 1032, 1033, 1034, 1035, 1036, 1037, 1038, 2, 9, 12, 13, 31 };
        public int GetShopFreeCard(int level, Dictionary<int, ParamItem> unLockedCardList)
        {
            //Dictionary<int, ParamItem> NList = new Dictionary<int, ParamItem>();
            //Dictionary<int, ParamItem> RList = new Dictionary<int, ParamItem>();
            //Dictionary<int, ParamItem> SRList = new Dictionary<int, ParamItem>();
            //Dictionary<int, ParamItem> SSRList = new Dictionary<int, ParamItem>();
            int card = 0;
            int rand = 0;//抽卡随机数

            if (level < 2)
            {
                int[] tempList = new int[] { 1000, 1001, 1002, 1012, 1028 };

                rand = NewRAND.Next(1, tempList.Length - 1);
                card = tempList[rand];
            }
            else
            {
                Dictionary<int, ParamItem> tempList = new Dictionary<int, ParamItem>();
                string quality = string.Empty;
                rand = NewRAND.Next(1, 10000);

                //if (rand >= 0 && rand < 6000)
                //{
                //    quality = CommonConst.CARD_QUALITY_COMMON;
                //}
                //else 
                if (rand >= 6000 && rand < 9000)
                {
                    quality = CommonConst.CARD_QUALITY_RARE;
                }
                else if (rand >= 9000 && rand <= 10000)
                {
                    quality = CommonConst.CARD_QUALITY_EPIC;
                }
                else
                {
                    quality = CommonConst.CARD_QUALITY_COMMON;
                    //quality = CommonConst.CARD_QUALITY_LEGENDARY;
                }

                tempList = GetAllCardList(unLockedCardList, quality);
                if (tempList.Count > 0)
                {
                    rand = NewRAND.Next(1, tempList.Count - 1);
                    card = tempList.ElementAt(rand).Value.Id;
                }
            }
           

            //Dictionary<int, CardSelect> selectList = new Dictionary<int, CardSelect>();

            //int count = 0;//计数
            //int id;
            //float num;
            //float needNum;
            //bool isEquip;
            //int weight;
            //float numParam;


            ////int listWeight = 0;//列表中权重累积值

            //int tureWeight = 0;//单张卡计算后的有效权重
            //int weightCeiling = 0;//单张卡权重区间上限
            //int weightFloor = 0;//单张卡权重区间下限

            //foreach (var item in tempList)//可抽取的卡牌按品质分类
            //{
            //    id = item.Value.Id;
            //    num = (float)item.Value.Num;
            //    needNum = (float)item.Value.NeedNum;
            //    quality = item.Value.Quality;
            //    isEquip = item.Value.IsEquip;
            //    weight = item.Value.Weight;

            //    tureWeight = 10;//单张卡牌有效权重初始化

            //    numParam = (needNum - num) / needNum;

            //    if (numParam < 0.1 && numParam > 0)//玩家卡牌越接近升级需求，越不容易出现在商店中
            //    {
            //        tureWeight -= 10;
            //    }

            //    else if (numParam <= 0)//玩家卡牌超过升级上限越多，越容易出现在商店中
            //    {
            //        tureWeight -= (int)(5 * numParam);
            //    }

            //    if (needNum == 0 & quality == "legendary")//玩家没有的传说卡不容易出现
            //    {
            //        tureWeight -= 10;
            //    }

            //    if (isEquip)//玩家出战卡牌较容易出现在商店中
            //    {
            //        tureWeight += 5;
            //    }

            //    tureWeight = Math.Max(tureWeight, 1);//有效权重不小于0

            //    if (tureWeight != 0 && item.Value.LevelUpable)
            //    {
            //        weightFloor = weightCeiling + 1;
            //        weightCeiling = weightCeiling + tureWeight;

            //        CardSelect cardSelect = new CardSelect();
            //        cardSelect.Id = id;
            //        cardSelect.WeightCeiling = weightCeiling;
            //        cardSelect.WeightFloor = weightFloor;
            //        cardSelect.Quality = quality;

            //        selectList.Add(count, cardSelect);
            //        count += 1;
            //    }
            //}

            //if (selectList.Count()==1)
            //{
            //    foreach (var item in selectList)
            //    {
            //        card = item.Value.Id;
            //    }
            //}

            //else
            //{
            //    rand = NewRAND.Next(1, weightCeiling);
            //    foreach (var item in selectList)
            //    {
            //        if (rand >= item.Value.WeightFloor && rand <= item.Value.WeightFloor)
            //        {
            //            card = item.Value.Id;
            //            break;
            //        }
            //    }
            //}

            return card;
        }

        private Dictionary<int, ParamItem> GetAllCardList(Dictionary<int, ParamItem> hasCardList, string quality)
        {
            Dictionary<int, ParamItem> unLockedCardList = new Dictionary<int, ParamItem>();

            DataList skillDataList = DataListManager.inst.GetDataList("SkillCard");
            DataList herolDataList = DataListManager.inst.GetDataList("HeroCard");
            DataList skillDevelopDataList = DataListManager.inst.GetDataList("SkillCardDevelop");
            DataList herolDevelopDataList = DataListManager.inst.GetDataList("HeroCardDevelop");

            foreach (var cardId in cardsId)
            {
                ParamItem info;
                //判断身上是否已经有这个卡
                if (!hasCardList.TryGetValue(cardId, out info))
                {
                    //没有这张卡
                    Data data = null;
                    Data propertyData = null;
                    //卡牌升级表中ID，+2 是直接取看是否有2级卡牌，没有就是不可升级
                    int dataId = cardId * 100 + 2;
                    //取出表中数据
                    if (CommonConst.SKILL_MIN_ID <= cardId && cardId <= CommonConst.SKILL_MAX_ID)
                    {
                        data = skillDataList.Get(cardId);
                        propertyData = skillDevelopDataList.Get(dataId);
                    }
                    else if (CommonConst.HERO_MIN_ID <= cardId && cardId <= CommonConst.HERO_MAX_ID)
                    {
                        data = herolDataList.Get(cardId);
                        propertyData = herolDevelopDataList.Get(dataId);
                    }
                    if (data == null)
                    {
                        //没有数直接过滤掉
                        continue;
                    }

                    info = new ParamItem();
                    info.Id = cardId;
                    info.Quality = data.GetString("cardquality");
                    //判断是否可升级
                    if (propertyData == null)
                    {
                        //没有数据是不可升级
                        continue;
                    }
                    else
                    {
                        if (info.Quality != quality)
                        {
                            //没有数据是不可升级
                            continue;
                        }
                        int cardCost = propertyData.GetInt("cardcost");
                        if (cardCost <= 0)
                        {
                            continue;
                        }
                        else
                        {
                            info.NeedNum = cardCost;
                            info.LevelUpable = true;
                        }
                    }
                }
                else
                {
                    if (info.Quality != quality)
                    {
                        //没有数据是不可升级
                        continue;
                    }
                    if (!info.LevelUpable)
                    {
                        continue;
                    }
                }
                unLockedCardList.Add(info.Id, info);
            }

            return unLockedCardList;
        }

        public List<int> GetShopSsrCardList(Dictionary<int, int> unLockedCardList)
        {
            List<int> list = new List<int>();
            int r = NewRAND.Next(0, 1);
            if (r == 0)
            {
                list.Add(1016);
            }
            return list;
        }

        public List<int> GetShopChestList(ChestParam chestParam)
        {
            List<int> chestList = new List<int>();

            chestList.Add(5901);
            chestList.Add(5902);
            chestList.Add(5903);

            int randDay = NewRAND.Next(10, 100);

            if (chestParam.OfflineDays >= 15 && chestParam.ReturnChest2Count <= 0)//离线超过15天出现第二档回归宝箱（暂为黄金宝箱），最多出现1次
            {
                chestList.Add(5919);
            }
            else if (chestParam.OfflineDays >= 5 && chestParam.ReturnChest1Count <= 0)//离线超过5天出现第一档回归宝箱（暂为白银宝箱），最多出现1次
            {
                chestList.Add(5920);
            }
            else if (chestParam.SevenDayOpenChestCount <= 3 && chestParam.LeaveChestCount <= 2 && chestParam.DiamondChestDay >= 10)//最近七天开启胜利宝箱的次数低于（包含）3次时出现流失宝箱，最多出现3次
            {
                chestList.Add(5921);
            }
            else if (randDay <= 20 && chestParam.AttractChest1Count <= 0)//概率出现第一档勾引宝箱，最多出现1次
            {
                chestList.Add(5916);
            }
            else if (randDay <= 20 && chestParam.AttractChest2Count <= 0)//购买过第一档勾引宝箱后，概率出现第二档勾引宝箱，最多出现1次
            {
                chestList.Add(5917);
            }
            else if (randDay <= 20 && chestParam.AttractChest3Count <= 0)//购买过第二档勾引宝箱后，概率出现第三档勾引宝箱，最多出现1次
            {
                chestList.Add(5918);
            }
            else if (chestParam.AccumulatedRecharge >= 500 && chestParam.ExpendChest1Count <= 0)//累积充值超过500，出现第一档付费宝箱，最多出现1次
            {
                chestList.Add(5913);
            }
            else if (chestParam.AccumulatedRecharge >= 1000 && chestParam.ExpendChest1Count <= 0)//累积充值超过1000，出现第二档付费宝箱，最多出现1次
            {
                chestList.Add(5914);
            }
            else if (chestParam.AccumulatedRecharge >= 5000 && chestParam.ExpendChest1Count <= 0)//累积充值超过5000，出现第三档付费宝箱，最多出现1次
            {
                chestList.Add(5915);
            }
            else if (chestParam.Diamond >= 5000 && chestParam.DiamondChestDay >= randDay)//当前钻石超过5000，且最近10天未出现钻石宝箱时，有概率出现
            {
                chestList.Add(5912);
            }
            else if (chestParam.Gold >= 100000 && chestParam.GoldChestDay >= randDay)//当前金币超过100000，且最近10天未出现钻石宝箱时，有概率出现
            {
                chestList.Add(5911500);
            }

            return chestList;
        }


        public int GetEquipQuality(List<int> qualityList)
        {
            // update
            // 1. 20210419 移除品质最高的4个，最后提升一档
            qualityList = qualityList.OrderByDescending(x=>x).ToList();
            for (int i = 0; i < 4; i++)
            {
                qualityList.RemoveAt(0);
            }
            
            int quality = 1;
            int max = qualityList.Max();
            int avarage = (int)Math.Ceiling(qualityList.Average());
            int anchor = (int)Math.Ceiling((avarage + max) / 2f);

            if (anchor > avarage)
            {
                quality = RAND.Range(anchor, max);
            }
            else if (anchor == avarage)
            {
                quality = anchor + 1;
            }

            if (RAND.Range(1, 10000) <= 1000)
            {
                quality += 1;
            }

            return quality + 1;
        }

        public int GetSoulBoneQuality(List<int> qualityList)
        {
            // update
            // 1. 20210419 移除品质最高的6个，最后提升一档
            qualityList = qualityList.OrderByDescending(x=>x).ToList();
            for (int i = 0; i < 6; i++)
            {
                qualityList.RemoveAt(0);
            }
            
            int quality = 1;
            int max = qualityList.Max();
            int avarage = (int)Math.Ceiling(qualityList.Average());
            int anchor = (int)Math.Ceiling((avarage + max) / 2f);

            if (anchor > avarage)
            {
                quality = RAND.Range(anchor, max);
            }
            else if (anchor == avarage)
            {
                quality = anchor + 1;
            }

            if (RAND.Range(1, 10000) <= 1000)
            {
                quality += 1;
            }

            return quality + 2;
        }

        public int GetOtherQuality(int battlerPower)
        {
            return 2;
        }
    }
}

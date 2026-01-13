using CommonUtility;
using ScriptInterfaces;
using System;
using System.Collections.Generic;

namespace ScriptWrapper
{
    public class RewardsManager : IRewardsManager
    {
        public List<int> GetBattleReward(int ladderLevel, bool isWinner,int ssrULNum)
        {
            if (ladderLevel <= 0)
            {
                return null;
            }
            int rand = NewRAND.Next(1, 10000);

            int[] goldNums = new int[19] { 10, 10, 11, 13, 14, 17, 20, 24, 28, 33, 38, 38, 38, 44, 44, 44, 50, 50, 50 };

            int boxType = 0;
            int goldNum = 0;

            float winnerParam = 0f;

            if (isWinner)
            {
                winnerParam = 1f;
                if (rand <= 17)//绝世传说
                {
                    boxType = (int)ChestType.type9;
                }
                else if (rand > 17 && rand <= 100)//神奇水晶
                {
                    boxType = (int)ChestType.type8;
                }
                else if (rand > 100 && rand <= 267)//水晶
                {
                    boxType = (int)ChestType.type7;
                }
                else if (rand > 267 && rand <= 434)//巨型铂金
                {
                    boxType = (int)ChestType.type6;
                }
                else if (rand > 434 && rand <= 1500)//奥秘之珍
                {
                    boxType = (int)ChestType.type5;
                }
                else if (rand > 1500 && rand <= 4000)//铂金
                {
                    boxType = (int)ChestType.type4;
                }
                else//黑铁
                {
                    boxType = (int)ChestType.type3;
                }
            }
            else
            {
                winnerParam = 0.5f;
            }

            if (boxType == (int)ChestType.type9 && ssrULNum <= 0)
            {
                boxType = (int)ChestType.type8;
            }

            int goldRandom = NewRAND.Next(-20, 20 - 1);
            goldNum = (int)(winnerParam * goldNums[ladderLevel - 1] * (100 + goldRandom) / 100);

            List<int> result = new List<int>();
            if (isWinner)
            {
                result.Add(goldNum);
                result.Add(boxType);
            }
            else
            {
                result.Add(goldNum);
            }

            return result;
        }

        public int GetRankingValue(int Ra, int Rb, int result)
        {
            double addValue = 0;
            if (Ra >= CommonConst.BATTLE_RANKING_VALUE_MINI && Rb >= CommonConst.BATTLE_RANKING_VALUE_MINI)
            {
                //实际胜负值
                double Sa = GetSa(result);
                double kValue = GetKValue(Ra);
                //玩家A预估值
                double Ea = 1.00 / (1.00 + Math.Pow(10.00, (Rb - Ra) / 400.00));
                //得分
                addValue = kValue * (Sa - Ea);

                if (addValue < 0 && Ra + addValue < CommonConst.BATTLE_RANKING_VALUE_MINI)
                {
                    addValue = CommonConst.BATTLE_RANKING_VALUE_MINI - Ra;
                }
            }
            else
            {
                if (Ra < CommonConst.BATTLE_RANKING_VALUE_MINI)
                {
                    addValue = CommonConst.BATTLE_RANKING_VALUE_MINI - Ra;
                }
            }
            return (int)addValue;
        }

        public int GetKValue(int Ra)
        {
            int k = 0;

            if (Ra < 7000)
            {
                k = 60;
            }
            else if (Ra >= 7000)
            {
                k = 20;
            }

            return k;
        }

        private double GetSa(int result)
        {
            double Sa = 0.00;
            switch ((BattleResult)result)
            {
                case BattleResult.Win:
                    Sa = 1.00;
                    break;
                case BattleResult.Fail:
                    Sa = 0.00;
                    break;
                case BattleResult.Tie:
                default:
                    Sa = 0.50;
                    break;
            }
            return Sa;
        }

        private class HerosRank
        {
            public string JobType { get; set; }
            public int DmgRank { get; set; }
            public int BDmgRank { get; set; }
            public int SvvtRank { get; set; }
            public float Score { get; set; }
        }

      

        /// <summary>
        /// 获得扫荡奖励
        /// </summary>
        /// <param name="forNum">可获得物品数量总数</param>
        /// <param name="typeList">物品档次的概率</param>
        /// <param name="itemList">物品档次和对应的可获得物品列表</param>
        /// <returns>奖励</returns>
        public Dictionary<int, int> GetOnePieceSweepReward(int forNum, int[] scores, List<int[]> typeList, Dictionary<int, List<int>> itemList)
        {
            //存放最终奖励，key 是物品ID， value 是物品数量
            Dictionary<int, int> reward = new Dictionary<int, int>();
            
            ////本次可能获得的奖励ID池，key 是物品档次， value 是物品ID
            //Dictionary<int, int> itemIdList = new Dictionary<int, int>();

            ////遍历所有档次，取出该档次可获得物品列表
            //foreach (var item in itemList)
            //{
            //    //在列表中随机出一个物品ID
            //    int itemId = GetRewardItemId(item.Value);
            //    //将物品ID存放在本次可获得奖励池中
            //    itemIdList[item.Key] = itemId;
            //}
            int score = NewRAND.Next(scores[0], scores[1]);
            //循环可获得物品总数
            for (int i = 0; i < forNum; i++)
            {
                //取一个随机值
                int rand = NewRAND.Next(1, 10000);
                //index 表示档次
                int index = 0;
                int[] typeInfo = null;
                //遍历档次概率，看可获得那个档次物品
                foreach (var type in typeList)
                {
                    typeInfo = null;
                    if (rand <= type[0])
                    {
                        //符合条件，退出循环
                        typeInfo = type;
                        break;
                    }
                    else
                    {
                        //不符合条件，档次+1
                        index++;
                    }
                }
                if (typeInfo == null)
                {
                    continue;
                }

                //取出档次对应的可获得物品ID
                List<int> items;
                if (itemList.TryGetValue(index, out items))
                {
                    //在列表中随机出一个物品ID
                    int itemId = GetRewardItemId(items);
                    int num = NewRAND.Next(typeInfo[1], typeInfo[2]);
                    //添加到奖励中
                    AddRewardItem(itemId, num, reward);

                    int itemScore = typeInfo[3] * num;
                    if (score > itemScore)
                    {
                        score -= itemScore;
                    }
                    else
                    {
                        return reward;
                    }
                }
                ////取出档次对应的可获得物品ID
                //int itemId;
                //if (itemIdList.TryGetValue(index, out itemId))
                //{
                //    //添加到奖励中
                //    AddRewardItem(itemId, reward);
                //}
            }
            return reward;
        }

        private int GetRewardItemId(List<int> itemList)
        {
            //随机一个列表中的Index，取出对应的值
            int rand = NewRAND.Next(0, itemList.Count - 1);
            return itemList[rand];
        }

        private void AddRewardItem(int itemId, int num, Dictionary<int, int> reward)
        {
            //物品ID大于0
            if (itemId > 0)
            {
                //查看是否已经添加过这个物品ID
                if (reward.ContainsKey(itemId))
                {
                    //添加过，直接+1
                    reward[itemId] += num;
                }
                else
                {
                    //未添加，赋值1
                    reward[itemId] = num;
                }
            }
        }
    }
}

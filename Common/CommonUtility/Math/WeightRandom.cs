/*************************************************
    文 件 : WeightRandom.cs
    日 期 : 2022年3月29日 14:04:08
    作 者 : jinzi
    策 划 : 
    说 明 : 权重随机
*************************************************/

using System;
using System.Collections.Generic;

namespace CommonUtility
{
    /// <summary>
    /// 随机对象
    /// </summary>
    public class CRandomObj
    {
        public int iId;
        public int iWeight;
    }

    /// <summary>
    /// 权重随机
    /// </summary>
    public class WeightRandom
    {
        private List<CRandomObj> lstRandomData = new List<CRandomObj>();
        private int iTotalWeight;
        private Random oRandom = new Random(new Guid().GetHashCode());

        /// <summary>
        /// 添加要随机的集合
        /// </summary>
        /// <param name="lstObj"></param>
        public void AddSources(List<CRandomObj> lstObj)
        {
            foreach (var info in lstObj)
            {
                iTotalWeight += info.iWeight;
                lstRandomData.Add(info);
            }
        }

        /// <summary>
        /// 像随机集合中添加元素
        /// </summary>
        /// <param name="oObj"></param>
        public void AddSource(CRandomObj oObj)
        {
            iTotalWeight += oObj.iWeight;
            lstRandomData.Add(oObj);
        }

        /// <summary>
        /// 进行随机-不删除
        /// </summary>
        /// <returns></returns>
        public int RandomElement()
        {
            int iWeight = RAND.Range(0, iTotalWeight);
            foreach (var item in lstRandomData)
            {
                if (iWeight <= item.iWeight)
                    return item.iId;

                iWeight -= item.iWeight;
            }

            return -1;
        }

        /// <summary>
        /// 随机-随机出来的元素删除
        /// </summary>
        /// <returns></returns>
        public int RandomElementDel()
        {
            int iWeight = NewRAND.Next(0, iTotalWeight + 1);
            foreach (var item in lstRandomData)
            {
                if (iWeight <= item.iWeight)
                {
                    iTotalWeight -= item.iWeight;
                    lstRandomData.Remove(item);
                    return item.iId;
                }

                iWeight -= item.iWeight;
            }

            return -1;
        }
    }
}
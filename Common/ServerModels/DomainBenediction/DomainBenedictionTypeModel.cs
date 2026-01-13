/*************************************************
    文 件 : DomainBenedictionTypeModel.cs
    日 期 : 2022年4月6日 17:07:15
    作 者 : jinzi
    策 划 : 
    说 明 : 神祠类型表结构
*************************************************/

using System.CodeDom;
using System.Collections.Generic;
using CommonUtility;
using DataProperty;
using Logger;

namespace ServerModels.DomainBenediction
{
    public class DomainBenedictionTypeModel
    {
        public int iId; /*\ 表id /*/
        public int iExpendNum; /*\ 消耗钻石数量 /*/
        public int iDrawNum; /*\ 抽取次数 /*/
        private List<CRandomObj> lstRandomInfo; /*\ 随机信息 /*/
        private List<string> lstRandomAwardAll; /*\ 随机奖励总的 通过 | 切割后的/*/
        public int iIntegralNum; /*\ 积分数 /*/
        public int iAwardCount; /*\ 随机奖励个数 /*/
        public string strBaseAward; /*\ 基础奖励 /*/

        public DomainBenedictionTypeModel(Data oTbData)
        {
            lstRandomInfo = new List<CRandomObj>();
            lstRandomAwardAll = new List<string>();
            
            iId = oTbData.ID;
            iExpendNum = oTbData.GetInt("ExpendNum");
            iDrawNum = oTbData.GetInt("DrawNum");
            string[] strRandomAward = oTbData.GetString("RandomAward").Split('|');
            string[] strWeight = oTbData.GetString("Weights").Split('|');
            if (strRandomAward.Length != strWeight.Length)
            {
                Log.ErrorLine("DomainBenedictionType table field RandomAward and Weights length not equality");
                return;
            }
            lstRandomAwardAll = new List<string>(strRandomAward);
            for (int iIndex = 0; iIndex < strRandomAward.Length; iIndex++)
            {
                CRandomObj oObj = new CRandomObj();
                oObj.iId = iIndex;
                int iWeight = 0;
                int.TryParse(strWeight[iIndex], out iWeight);
                oObj.iWeight = iWeight;
                lstRandomInfo.Add(oObj);
            }

            iIntegralNum = oTbData.GetInt("IntegralNum");
            iAwardCount = oTbData.GetInt("RandomAwardNum");
            strBaseAward = oTbData.GetString("FixedAwardBase");
        }

        /// <summary>
        /// 随机奖励信息
        /// </summary>
        /// <returns></returns>
        public List<string> RandomAwardInfo()
        {
            List<string> lstAward = new List<string>();
            WeightRandom oRandom = new WeightRandom();
            oRandom.AddSources(lstRandomInfo);
            for (int i = 0; i < iAwardCount; i++)
            {
                int iIndex = oRandom.RandomElement();
                if (iIndex < 0 || iIndex >= lstRandomAwardAll.Count)
                {
                    continue;
                }
                
                lstAward.Add(lstRandomAwardAll[iIndex]);
            }

            return lstAward;
        }
    }
}
/*************************************************
    文 件 : SpaceTimeTowerProduct.cs
    日 期 : 2022年3月28日 16:12:10
    作 者 : jinzi
    策 划 : 费腾
    说 明 : SpaceTimeTowerProduct 表实例
*************************************************/

using System.Collections.Generic;
using DataProperty;
using EnumerateUtility;
using EnumerateUtility.SpaceTimeTower;

namespace ServerModels
{
    public class SpaceTimeTowerProduct
    {
        public int iId;                                 /*\ id /*/
        public EnumSpaceTimeProductType eProductType;   /*\ 商品类型 /*/
        public List<string> lstFuncParam;               /*\ 功能参数 /*/
        public int iExpend;                             /*\ 消耗 /*/
        public string strAward;                         /*\ 奖励 /*/
        public int iShopBuyNum;                         /*\ 商城最大购买次数 /*/
        public int iHouseMaxNum;                        /*\ 时空屋商品使用最大次数 /*/

        public SpaceTimeTowerProduct(Data oData)
        {
            lstFuncParam = new List<string>();
            
            iId = oData.ID;
            eProductType = (EnumSpaceTimeProductType) oData.GetInt("ProductType");
            string strFuncParam = oData.GetString("FuncParam");
            string[] strParam = strFuncParam.Split('|');
            foreach (var info in strParam)
            {
                lstFuncParam.Add(info);
            }
            iExpend = oData.GetInt("Expend");
            strAward = oData.GetString("Award");
            iShopBuyNum = oData.GetInt("ShopMaxBuyNum");
            iHouseMaxNum = oData.GetInt("HouseMaxUseNum");
        }
    }
}
/*************************************************
    文 件 : SpaceTimeTowerShop.cs
    日 期 : 2022年3月28日 16:34:27
    作 者 : jinzi
    策 划 : 费腾
    说 明 : SpaceTimeTowerShop 表对应类
*************************************************/

using System.Collections.Generic;
using CommonUtility;
using DataProperty;
using EnumerateUtility;

namespace ServerModels
{
    public class SpaceTimeTowerShop
    {
        public int iId;
        public SpaceTimeEventType eShopType;
        public List<int> lstProductId;
        public int iRandomNum;
        public List<int> lstWeight;
        public List<int> HouseFilledProducts;
        public List<int> HouseFilledProductsWeight;

        public SpaceTimeTowerShop(Data oData)
        {
            lstProductId = new List<int>();
            lstWeight = new List<int>();
            
            iId = oData.ID;
            eShopType = (SpaceTimeEventType) oData.GetInt("ShopType");
            iRandomNum = oData.GetInt("RandomNum");
            string strProductId = oData.GetString("ProductId");
            string[] strProduct = strProductId.Split('|');
            foreach (var id in strProduct)
            {
                int iProductId = 0;
                int.TryParse(id, out iProductId);
                lstProductId.Add(iProductId);
            }

            string strWeight = oData.GetString("Weight");
            string[] str = strWeight.Split('|');
            foreach (var weight in str)
            {
                int iWeight = 0;
                int.TryParse(weight, out iWeight);
                lstWeight.Add(iWeight);
            }

            HouseFilledProducts = new List<int>();
            HouseFilledProductsWeight = new List<int>();
            
            string filledProducts = oData.GetString("HouseFilledProducts");
            string[] filledProductsStr = filledProducts.Split('|');
            foreach (var productStr in filledProductsStr)
            {
                string[] product = StringSplit.GetArray(":", productStr);
                if (product.Length != 2)
                {
                    continue;
                }
                int iProductId = 0;
                int.TryParse(product[0], out iProductId);
                HouseFilledProducts.Add(iProductId);
                int iWeight = 0;
                int.TryParse(product[1], out iWeight);
                HouseFilledProductsWeight.Add(iWeight);
            }
        }
    }
}
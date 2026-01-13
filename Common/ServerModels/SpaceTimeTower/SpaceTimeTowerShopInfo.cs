/*************************************************
    文 件 : SpaceTimeTOwerShopInfo.cs
    日 期 : 2022年3月29日 10:42:43
    作 者 : jinzi
    策 划 : 费腾
    说 明 : 时空塔商城数据存储
*************************************************/

using System.Collections.Generic;
using EnumerateUtility;

namespace ServerModels
{
    public class SpaceTimeTowerShopInfo
    {
        private SpaceTimeEventType eShopType; /*\ 商店类型 /*/

        public SpaceTimeEventType EShopType
        {
            get => eShopType;
            set => eShopType = value;
        }

        private List<int> lstProductId; /*\ 商品id /*/

        public List<int> LstProductId
        {
            get => lstProductId;
            set => lstProductId = value;
        }

        private Dictionary<int, int> dicBuyNum; /*\ 商品购买次数(可以理解为使用次数) /*/

        public Dictionary<int, int> DicBuyNum
        {
            get => dicBuyNum;
            set => dicBuyNum = value;
        }

        public SpaceTimeTowerShopInfo(SpaceTimeEventType eShopType)
        {
            lstProductId = new List<int>();
            dicBuyNum = new Dictionary<int, int>();
            this.eShopType = eShopType;
        }

        /// <summary>
        /// 清理商城
        /// </summary>
        public void ClearShopInfo()
        {
            eShopType = SpaceTimeEventType.None;
            lstProductId.Clear();
            dicBuyNum.Clear();
        }
    }
}
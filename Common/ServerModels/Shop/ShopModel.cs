using System;
using System.Collections.Generic;
using EnumerateUtility;
using DataProperty;
using CommonUtility;
using System.Linq;

namespace ServerModels
{
    public class ShopModel
    {
        private List<TimeSpan> refreshTime = new List<TimeSpan>();
        private Dictionary<int, int> refreshPrice = new Dictionary<int, int>();

        public ShopType ShopType { get; private set; }
        public CurrenciesType CurrenciesType { get; private set; }
        public ShopRefreshType ShopRefreshType { get; private set; }

        public ShopModel(Data data)
        {
            BindData(data);
        }

        public bool CanFreshByUser()
        {
            return ShopRefreshType == ShopRefreshType.User;
        }

        public int GetRefreshCost(int currCount)
        {
            foreach (var kv in refreshPrice)
            {
                if (currCount >= kv.Key)
                {
                    return kv.Value;
                }
            }
            return 0;
        }

        private void BindData(Data data)
        {
            ShopType = (ShopType)data.ID;
            CurrenciesType = (CurrenciesType)data.GetInt("RefeshCurrency");
            ShopRefreshType = (ShopRefreshType)data.GetInt("ShopRefeshType");
            string freshStr = data.GetString("RefreshPrice");

            if (!string.IsNullOrEmpty(freshStr))
            {
                Dictionary<int, int> countCost = StringSplit.GetKVPairs(freshStr);
                if (countCost.Count > 0)
                {
                    refreshPrice = countCost.OrderByDescending(kv => kv.Key).ToDictionary(kv => kv.Key, kv => kv.Value);
                }
            }
        }
    }
}

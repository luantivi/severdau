using CommonUtility;
using DataProperty;
using EnumerateUtility;
using EnumerateUtility.Timing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class CommonShopModel
    {
        public int ShopId { get; private set; }
        public CurrenciesType RefreshCurrency { get; private set; }
        public CommonShopRefresh RefreshType { get; private set; }
        //public CounterType CounterType { get; private set; }
        public LimitType LimitType { get; private set; }

        private Dictionary<int, int> refreshPrice = new Dictionary<int, int>();
        public bool IsRegular { get; private set; }
        public RefreshFreqType RefreshFreq { get; private set; }
        public bool CouponUse { get; private set; }

        private List<int[]> groupCounts = new List<int[]>();

        public List<int[]> GroupCounts
        {    
            get { return groupCounts; }
            set { groupCounts = value; }          
        }

        public DateTime ShowStart { get; private set; }
        public DateTime ShowEnd { get; private set; }

        public CommonShopModel(Data data)
        {
            ShopId = data.ID;
            RefreshCurrency = (CurrenciesType)data.GetInt("RefreshCurrency");
            RefreshType = (CommonShopRefresh)data.GetInt("RefreshType");
            //CounterType = (CounterType)data.GetInt("CounterId");
            LimitType = (LimitType)data.GetInt("LimitId");
            string refreshPriceStr = data.GetString("RefreshPrice");
            if (!string.IsNullOrEmpty(refreshPriceStr))
            {
                Dictionary<int, int> countCost = StringSplit.GetKVPairs(refreshPriceStr);
                if (countCost.Count > 0)
                {//降序
                    refreshPrice = countCost.OrderByDescending(kv => kv.Key).ToDictionary(kv => kv.Key, kv => kv.Value);
                }
            }
            string groupCountStr = data.GetString("GroupCount");
            if (!string.IsNullOrEmpty(groupCountStr))
            {
                string[] groupCounts = StringSplit.GetArray("|", groupCountStr);
                foreach (string groupCount in groupCounts)
                {
                    string[] group = StringSplit.GetArray(":", groupCount);
                    GroupCounts.Add(new int[] { int.Parse(group[0]), int.Parse(group[1]) });
                }
            }
            IsRegular = data.GetBoolean("IsRegular");
            RefreshFreq = (RefreshFreqType)data.GetInt("RefreshFreq");
            CouponUse = data.GetBoolean("UseCoupon");

            string showStart = data.GetString("ShowStart");
            if (!string.IsNullOrEmpty(showStart))
            {
                ShowStart = DateTime.Parse(showStart);
            }
            else
            {
                ShowStart = DateTime.MinValue;
            }
            string showEnd = data.GetString("ShowEnd");
            if (!string.IsNullOrEmpty(showEnd))
            {
                ShowEnd = DateTime.Parse(showEnd);
            }
            else
            {
                ShowEnd = DateTime.MinValue;
            }
        }

        public bool CanFreshByUser()
        {
            return (RefreshType == CommonShopRefresh.User) || (RefreshType == CommonShopRefresh.Both);
        }

        public bool CanAutoFresh()
        {
            return (RefreshType == CommonShopRefresh.Auto) || (RefreshType == CommonShopRefresh.Both);
        }

        public int GetRefreshPrice(int curCount)
        {
            foreach (var kv in refreshPrice)
            {
                if (curCount >= kv.Key)
                {
                    return kv.Value;
                }
            }
            return 0;
        }
    }
}

using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class DelegConfigModel
    {
        //每日玩法次数
        public int TimesPerDay { get; private set; }
        //可购买次数上限
        public int BuyTimes { get; private set; }
        //购买价格
        public string Price { get; private set; }
        //刷新任务所需钻石数
        public string RenewFee { get; private set; }
        //秒CD价格
        public int AccelerateFee { get; private set; }
        //每日重置时间
        public int RefreshTiming { get; private set; }//

        public DelegConfigModel(Data data)
        {
            TimesPerDay = data.GetInt("TimesPerDay");
            BuyTimes = data.GetInt("BuyTimes");
            Price = data.GetString("Price");
            RenewFee = data.GetString("RenewFee");
            AccelerateFee = data.GetInt("AccelerateFee");
            RefreshTiming = data.GetInt("RefreshTiming");
        }
    }
}

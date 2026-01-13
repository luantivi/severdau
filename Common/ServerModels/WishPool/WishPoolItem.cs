using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class WishPoolItem1
    {
        public int Id;
        public int Level;
        public string Consume;
        public string Obtain;

        public int ConsumeItemId;
        public int ConsumeNum;
        public int ObtainItemId;
        public string ObtainNum;

        public int ObtainLow;
        public int ObtainHigh;

        public void Generate()
        {
            string[] temps = Consume.Split(':');
            ConsumeItemId = int.Parse(temps[0]);
            ConsumeNum = int.Parse(temps[1]);

            temps = Obtain.Split(':');
            ObtainItemId = int.Parse(temps[0]);
            ObtainNum = temps[1];
            temps = temps[1].Split('-');
            ObtainLow = int.Parse(temps[0]);
            ObtainHigh = int.Parse(temps[1]);
        }
    }

    public class WishPoolItem2 //确定是钻石
    {
        public int Id;
        public string ObtainRule;
        public int ObtainBase;
        public string OpenTimeRule;

        public int ObtainHigh;
        public int ObtainLow;

        public int LimitDiamond;

        public string OverLimitObtain;
        public int OverLimitObtainHigh;
        public int OverLimitObtainLow;

        public void Generate()
        {
            string[] temp = ObtainRule.Split('-');
            ObtainLow = int.Parse(temp[0]);
            ObtainHigh = int.Parse(temp[1]);

            ObtainLow = (int)(ObtainLow * (float)ObtainBase / 10000);
            ObtainHigh = (int)(ObtainHigh * (float)ObtainBase / 10000);

            temp = OverLimitObtain.Split('-');
            OverLimitObtainLow = int.Parse(temp[0]);
            OverLimitObtainHigh = int.Parse(temp[1]);

            OverLimitObtainLow = (int)(OverLimitObtainLow * (float)LimitDiamond / 10000);
            OverLimitObtainHigh = (int)(OverLimitObtainHigh * (float)LimitDiamond / 10000);
        }

        public WishPoolItem2 Clone()
        {
            WishPoolItem2 temp = new WishPoolItem2();

            temp.Id = Id;
            temp.ObtainBase = ObtainBase;
            temp.OpenTimeRule = OpenTimeRule;
            temp.ObtainRule = ObtainRule;
            temp.ObtainHigh = ObtainHigh;
            temp.ObtainLow = ObtainLow;
            temp.LimitDiamond = LimitDiamond;
            temp.OverLimitObtainHigh = OverLimitObtainHigh;
            temp.OverLimitObtainLow = OverLimitObtainLow;

            return temp;
        }
    }
}

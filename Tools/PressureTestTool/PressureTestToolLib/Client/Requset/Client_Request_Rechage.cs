using Message.Client.Protocol.CGate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PressureTestToolLib
{
    public partial class Client
    {
        public void Recharge(List<string> paramList)
        {
            MSG_CG_BUY_RECHARGE_GIFT msg = new MSG_CG_BUY_RECHARGE_GIFT();
            msg.GiftId = int.Parse(paramList[0]);
            if (paramList.Count == 3)
            {
                msg.UidHigh = uint.Parse(paramList[1]);
                msg.UidLow = uint.Parse(paramList[2]);
            }
            Net.Send(msg);
        }

        public void RequestReceiveReward()
        {
        }
    }
}

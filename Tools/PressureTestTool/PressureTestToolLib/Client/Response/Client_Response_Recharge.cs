using Logger;
using Message.Gate.Protocol.GateC;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PressureTestToolLib
{
    public partial class Client
    {
        public void OnResponse_RechatgeGift(MemoryStream stream)
        {
            MSG_ZGC_RECHARGE_GIFT msg = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RECHARGE_GIFT>(stream);
            if (msg.Result != 1)
            {
                Log.Warn($"client {GetAccountName()} test recharge gift fail, error code {msg.Result}");
                return;
            }
        }
    }
}

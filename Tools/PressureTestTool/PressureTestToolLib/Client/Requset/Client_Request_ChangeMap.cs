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
        public void ChangeMap(int zoneNpcId)
        {
            MSG_CG_AUTOPATHFINDING msg = new MSG_CG_AUTOPATHFINDING()
            {
                TargetId = zoneNpcId,
                TargetType = 1
            };
            Net.Send(msg);
        }
    }
}

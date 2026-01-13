using Logger;
using Message.Client.Protocol.CGate;
using Message.Gate.Protocol.GateC;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilityLibrary;

namespace PressureTestToolLib
{
    public partial class Client
    {
        int index;
        private void OnResponse_GetArenaChallengers(MemoryStream stream)
        {
            MSG_ZGC_GET_ARENA_CHALLENGERS msg = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GET_ARENA_CHALLENGERS>(stream);
            if (msg.Result != 1)
            {
                Log.Warn($"client {GetAccountName()} get arena challengers fail, error code {msg.Result}");
                return;
            }
            else
            {
                index = NewRAND.Next(1, 4);
                MSG_CG_SHOW_ARENA_CHALLENGER request = new MSG_CG_SHOW_ARENA_CHALLENGER()
                {
                    Index = index,             
                };
                Net.Send(request);
            }
        }

        private void OnResponse_GetArenaHeroInfo(MemoryStream stream)
        {
            MSG_ZGC_ARENA_CHALLENGER_HERO_INFO msg = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ARENA_CHALLENGER_HERO_INFO>(stream);
            if (msg.Result != 1)
            {
                Log.Warn($"client {GetAccountName()} get arena hero info fail, error code {msg.Result}");
                return;
            }
            else
            {
                MSG_CG_ENTER_ARENA_MAP request = new MSG_CG_ENTER_ARENA_MAP()
                {
                    Index = index,
                };
                Net.Send(request);
            }
        }     
    }
}

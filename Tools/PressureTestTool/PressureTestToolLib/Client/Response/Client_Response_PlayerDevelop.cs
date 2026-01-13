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
        private List<int> absorbList = new List<int>();
        private DateTime absorbTime { get; set; }

        private void OnResponse_HeroLevelUp(MemoryStream stream)
        {
            MSG_ZGC_HERO_LEVEL_UP msg = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HERO_LEVEL_UP>(stream);
            if (msg.Result != 1)
            {
                Log.Warn($"client {GetAccountName()} hero level up fail, error code {msg.Result}");
                return;
            }
        }

        private void OnResponse_HeroAwaken(MemoryStream stream)
        {
            MSG_ZGC_HERO_AWAKEN msg = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HERO_AWAKEN>(stream);
            if (msg.Result != 1)
            {
                Log.Warn($"client {GetAccountName()} hero awaken fail, error code {msg.Result}");
                return;
            }
            if (inTask)
            {
                Request_TaskComplete();
            }
        }

        private void OnResponse_AbsorbSoulRing(MemoryStream stream)
        {
            MSG_ZGC_ABSORB_SOULRING msg = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ABSORB_SOULRING>(stream);
            if (msg.Result != 1)
            {
                Log.Warn($"client {GetAccountName()} hero {msg.HeroId} absorb soul ring fail, error code {msg.Result}");
                return;
            }           
            if (replace)
            {
                replace = false;
                if (inTask)
                {
                    Request_TaskComplete();
                }
            }
            else 
            {
                absorbTime = DateTime.Now;
                absorbList.Add(msg.HeroId);
            }
        }

        private void OnResponse_AbsorbFinish(MemoryStream stream)
        {
            MSG_ZGC_ABSORB_FINISH msg = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ABSORB_FINISH>(stream);
            if (msg.Result != 1)
            {
                Log.Warn($"client {GetAccountName()} hero {msg.HeroId} absorb finish fail, error code {msg.Result}");
                return;
            }
            if (inTask)
            {
                Request_TaskComplete();
            }
        }

        private void OnResponse_EquipEquipment(MemoryStream stream)
        {
            MSG_ZGC_EQUIP_EQUIPMENT_RESULT msg = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_EQUIP_EQUIPMENT_RESULT>(stream);
            if (msg.Result != 1)
            {
                Log.Warn($"client {GetAccountName()} hero {msg.HeroId} equip equipment fail, error code {msg.Result}");
                return;
            }
            if (inTask)
            {
                Request_TaskComplete();
            }
        }
    }
}

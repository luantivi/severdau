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
        int soulRingId = 0;
        public void HeroLevelUp(int heroId)
        {
            MSG_CG_HERO_LEVEL_UP msg = new MSG_CG_HERO_LEVEL_UP()
            {
                HeroId = heroId
            };
            Net.Send(msg);
        }

        public void HeroAwaken(int heroId)
        {
            MSG_CG_HERO_AWAKEN msg = new MSG_CG_HERO_AWAKEN()
            {
                HeroId = heroId
            };
            Net.Send(msg);
        }

        //public void HeroOperateCRUD(int heroId)
        //{
        //    MSG_CG_HERO_CRUD msg = new MSG_CG_HERO_CRUD()
        //    {
        //        HeroId = heroId
        //    };
        //    Net.Send(msg);
        //}

        public void Request_SoulRingAbsorb(int heroId, int slot, int itemId)
        {        
            Dictionary<ulong, Item> dic;
            itemList.TryGetValue(itemId, out dic);
            if (dic == null)
            {
                return;
            }
            Item item = dic.Values.FirstOrDefault();
            if (item == null)
            {
                return;
            }
            MSG_CG_ABSORB_SOULRING msg = new MSG_CG_ABSORB_SOULRING()
            {
                HeroId = heroId,
                SoulRingUidHigh = item.UidHigh,
                SoulRingUidLow = item.UidLow,
                Slot = slot
            };
             Net.Send(msg);
        }       

        public void Request_AbsorbFinish(int heroId)
        {
            MSG_CG_ABSORB_FINISH msg = new MSG_CG_ABSORB_FINISH();
            msg.HeroId = heroId;
            Net.Send(msg);
        }

        #region 装备
        private void Request_Equipment(int heroId)
        {
            Dictionary<ulong, Item> dic;
            itemList.TryGetValue(3330111, out dic);
            if (dic == null)
            {
                return;
            }
            Item item = dic.Values.FirstOrDefault();
            if (item == null)
            {
                return;
            }
            MSG_CG_EQUIP_EQUIPMENT msg = new MSG_CG_EQUIP_EQUIPMENT()
            {
                HeroId = heroId,
                UidHigh = item.UidHigh,
                UidLow = item.UidLow,
            };
            Net.Send(msg);
        }
        #endregion
    }
}

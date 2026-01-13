using Logger;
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
        private DateTime searchTime;
        private DateTime addFriendTime;
        public void SearchFriend()
        {
            if (Player.CharInfo == null)
            {
                return;
            }
            MSG_CG_FRIEND_SEARCH msg = new MSG_CG_FRIEND_SEARCH();
            msg.KeyWord = "#"+ (Player.CharInfo.Uid - 1);
            Net.Send(msg);
            searchTime = DateTime.Now;
            Log.Info($"client uid {Player.CharInfo.Uid} name {GetAccountName()} request search friend");
        }

        public void AddFriend()
        {
            if (Player.CharInfo == null)
            {
                return;
            }
            MSG_CG_FRIEND_ADD msg = new MSG_CG_FRIEND_ADD();
            msg.FriendUid = Player.CharInfo.Uid - 1;
            msg.Flag = 1;
            Net.Send(msg);
            addFriendTime = DateTime.Now;
            Log.Info($"client uid {Player.CharInfo.Uid} name {GetAccountName()} request add friend");
        }
    }
}

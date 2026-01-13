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
        private void OnResponse_SearchFriend(MemoryStream stream)
        {
            MSG_ZGC_FRIEND_SEARCH msg = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_FRIEND_SEARCH> (stream);
            if (msg.Result != 1)
            {
                Log.Warn($"client uid {Player.CharInfo.Uid} name {GetAccountName()} search friend failed");
                return;
            }
            Log.Info($"client uid {Player.CharInfo.Uid} name {GetAccountName()} search friend response duration {(DateTime.Now - searchTime).Milliseconds}");           
        }

        private void OnResponse_AddFriend(MemoryStream stream)
        {
            MSG_ZGC_FRIEND_ADD msg = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_FRIEND_ADD>(stream);
            if (msg.Result != 1)
            {
                Log.Warn($"client uid {Player.CharInfo.Uid} name {GetAccountName()} add friend {msg.FriendUid} failed");
                return;
            }
            Log.Info($"client uid {Player.CharInfo.Uid} name {GetAccountName()} add friend {msg.FriendUid} response duration {(DateTime.Now - addFriendTime).Milliseconds}");
        }
    }
}

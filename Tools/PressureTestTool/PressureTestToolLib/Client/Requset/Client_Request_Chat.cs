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
        private DateTime chatTime;
        public void Chat(List<string> paramList)
        {
            if (Player.CharInfo == null)
            {
                return;
            }
            MSG_CG_CHAT msg = new MSG_CG_CHAT();
            msg.ChatChannel  = int.Parse(paramList[0]);
            msg.Content = paramList[1];
            msg.EmojiId = int.Parse(paramList[2]);
            msg.Param = int.Parse(paramList[3]);

            Net.Send(msg);
            chatTime = DateTime.Now;
            Log.Info($"client uid {Player.CharInfo.Uid} name {GetAccountName()} chat");
        }      
    }
}

using Message.Barrack.Protocol.BarrackC;
using Message.Gate.Protocol.GateC;
using System.Collections.Generic;

namespace PressureTestToolLib
{
    public partial class Client
    {
        List<BC_CHARACTER_SIMPLE_INFO> loginedServers = new List<BC_CHARACTER_SIMPLE_INFO>();
        List<MSG_GC_ENTER_CHARACTER_INFO> characterList = new List<MSG_GC_ENTER_CHARACTER_INFO>();

        public int Id { get; set; }


        public void SetAccountName(string name)
        {
            Player.AccountName = name;
        }

        public string GetAccountName()
        {
            return Player.AccountName;
        }

        public bool IsLogin()
        {
            return Player.IsLogin;
        }

        private int ChoseOneLoginedServer()
        {
            int mainId = 0;
            if (loginedServers.Count > 0)
            {
                mainId = loginedServers[0].ServerId;
            }
            else
            {
                mainId = host.ServerId;
            }
            return mainId;
        }

        public int ChoseOneCharacter()
        {
            int uid = characterList[0].Uid;
            return uid;
        }
    }
}

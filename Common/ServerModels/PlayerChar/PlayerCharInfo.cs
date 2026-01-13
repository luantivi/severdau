using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels.PlayerChar
{
    public class PlayerCharInfo
    {
        public int MainId = 0;
        public int Uid = 0;
        public int MapId = 0;
        public float PosX = 0;
        public float PosY = 0;
        public int Channel = 0;
        public DateTime LastLoginTime;
        public DateTime LastLevelUpTime;
        public DateTime LastPhyRecoveryTime;
        public string HeroInfo = string.Empty;
        public int CumulateDays = 0;
        public int CumulateOnlineTime = 0;
    }
}

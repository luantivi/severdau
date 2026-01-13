using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class MainBattleQueueInfo
    {
        public int QueueNum { get; set; }
        public string QueueName { get; set; }
        public int BattleState { get; set; }//出战状态 出战1 未出战0
        public Dictionary<int, int> HeroPosList = new Dictionary<int, int>();
        public ulong PetUid { get; set; }

        public string GetHeroPosStringInfo()
        {
            string heroPosStr = string.Empty;
            foreach (var heroPos in HeroPosList)
            {
                heroPosStr += heroPos.Key + ":" + heroPos.Value + "|";
            }       
            return heroPosStr;
        }
    }
}

using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class MainBattleQueueModel
    {
        public int Id { get; private set; }
        public int LevelLimit { get; private set; }
        public int CostDiamond { get; private set; }
        public bool LevelUnlock { get; private set; }
        public bool UnlockAhead { get; private set; }
        public string DefaultName { get; private set; }

        public MainBattleQueueModel(Data data)
        {
            Id = data.ID;
            LevelLimit = data.GetInt("LevelLimit");
            CostDiamond = data.GetInt("CostDiamond");
            LevelUnlock = data.GetBoolean("LevelUnlock");
            UnlockAhead = data.GetBoolean("UnlockAhead");
            DefaultName = data.GetString("DefaultName");
        }
    }
}

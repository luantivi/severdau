using DataProperty;
using EnumerateUtility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class CampScoreRuleModel
    {
        public int ID { get; private set; }
        public int BattleLayoutScore { get; private set; }
        public int GatherScore { get; private set; }
        public int NeutralScore { get; private set; }

        public CampScoreRuleModel(Data data)
        {
            ID = data.ID;
            BattleLayoutScore = data.GetInt("BattleLayoutScore");
            GatherScore = data.GetInt("GatherScore");
            NeutralScore = data.GetInt("NeutralScore");
        }
    }
}

using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class CrossBossPassReward
    {
        public int Id { get; private set; }
        public string PassReward { get; private set; }

        public CrossBossPassReward(Data data)
        {
            Id = data.ID;
            PassReward = data.GetString("PassReward");
        }
    }
}

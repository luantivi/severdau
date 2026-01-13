using CommonUtility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{

    public class EnhancedNatures : Natures
    {
        public int GetBattlePower()
        {
            return battlePower;
        }

        public bool SetBattlePower(int power)
        {
            battlePower = power;
            return true;
        }
        private int battlePower = 0;
    }

}

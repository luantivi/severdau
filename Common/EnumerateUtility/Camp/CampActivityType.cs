using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EnumerateUtility
{
    public enum CampActivityType
    {
        Default = 1,       //周活动
        Build = 2,          //建设        
        BattleAssart =3,    //开荒
        BattleFinal = 4,     //决战
    }

    public enum CampBattleStep
    {
        Rest = 0,
        Assart = 1,
        Final =2,
    }

    public enum FortState
    {
        None = 0,
        Monster = 1,
        Defender = 2,
    }
}

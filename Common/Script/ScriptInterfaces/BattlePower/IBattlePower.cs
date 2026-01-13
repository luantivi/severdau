using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CommonUtility;

namespace ScriptInterfaces
{
    public interface IBattlePower:IBaseScript
    {
        int CaculateBattlePower(Natures natureList);
        int CaculateItemScore(Natures natureList);

        int CaculateItemScore2(Dictionary<NatureType, long> natureList);

        int CaculateSoulBoneScore(Dictionary<NatureType, long> natureList);
    }
}

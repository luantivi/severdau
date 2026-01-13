using CommonUtility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ScriptInterfaces
{
    public interface ISoulRingManager: IBaseScript
    {
        int GetHelpAbsorbAbTime(int slot, int friendScore);
        Dictionary<NatureType, int> GetBaseMainAttrs(int year, List<NatureType> mainAttrTypes);
        Dictionary<NatureType, int> GetEnhanceMainAttrs(int level, Dictionary<NatureType, int> baseMainAttrs);
        int GetMaxLevel(int year);
        Dictionary<NatureType, int> GetUltAttrs(int level, List<NatureType> ultAttrTypes);
        int GetYearByBox(int position, int quality);
        int GetYear(int diffcuty, int research);
        int GetAbsorbHeroLevel(int year);
        int GetNatureGrowthFactor(int year);
        int GetElementGrowthFactor(int year);
        int GetMaxYear(int research);
    }
}

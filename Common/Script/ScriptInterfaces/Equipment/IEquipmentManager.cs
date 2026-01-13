using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ScriptInterfaces
{
    public interface IEquipmentManager: IBaseScript
    {
        int GetUpgradeSuccessRate(int baseRate, Dictionary<int, int> typeIdAndNum);
        Dictionary<int, int> GetUpgradeNatureValue(int heroLevel,int part, int level, int color, HashSet<int> baseNatures);
        int GetInjectionUpperLimit(int slotId, int natureType, int level,int color);
    }
}

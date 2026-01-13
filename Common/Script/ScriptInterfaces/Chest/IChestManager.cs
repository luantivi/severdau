using CommonUtility;
using System;
using System.Collections.Generic;

namespace ScriptInterfaces
{
    public interface IChestManager : IBaseScript
    {
        Dictionary<int, int> GetCardListFromChest(int typeId, int ladderLevel, Dictionary<int, ParamItem> unLockedCardList);
        int GetCost2Open(float costPerMin, TimeSpan cdTime);
        Dictionary<int, int> GetCoinFromChest(int typeId, int ladderLevel,bool isShopChest);

    }
}

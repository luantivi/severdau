using CommonUtility;
using ServerModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ScriptInterfaces
{
    public interface IShopWrapper : IBaseScript
    {
        List<int> GetShopCardList(Dictionary<int, ParamItem> unLockedCardList);

        List<int> GetShopSsrCardList(Dictionary<int, int> unLockedCardList);

        List<int> GetShopChestList(ChestParam chestParam);

        int GetShopFreeCard(int level, Dictionary<int, ParamItem> unLockedCardList);

        int GetEquipQuality(List<int> qualityList);

        int GetSoulBoneQuality(List<int> qualityList);

        int GetOtherQuality(int battlerPower);
    }
}

using CommonUtility;
using System.Collections.Generic;

namespace ScriptInterfaces
{
    public interface IRewardsManager : IBaseScript
    {
        List<int> GetBattleReward(int ladderLevel, bool isWinner,int ssrULNum);

        int GetRankingValue(int Ra, int Rb, int result);


        Dictionary<int, int> GetOnePieceSweepReward(int forNum, int[] score, List<int[]> typeList, Dictionary<int, List<int>> itemList);

    }

}

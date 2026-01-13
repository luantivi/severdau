using System.Collections.Generic;

namespace ScriptInterfaces
{
    public interface ITowerManager : IBaseScript
    {
        float CaculateDungeonGrowth(int battlePower, int chapter, int chapterNodeIndex, Dictionary<int, int> qualityBuffCount, int difficulty);
        float CaculateIslandChallengeDungeonGrowth(int battlePower, int chapter, int node, int difficulty);
    }
}

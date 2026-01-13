using CommonUtility;
using System;
using System.Collections.Generic;

namespace ScriptInterfaces
{
    public interface IRobotAIManager : IBaseScript
    {
        int GetActionDamage(int bhId, int level);
        Vec2 GetHpPosition(Vec2 targetPos, List<PositionParam> paramList);
        Vec2 GetHeroAttackPosition(Vec2 targetPos, List<PositionParam> paramList);

        float GetCommonQualityLevel(int qualityLevel, string quality);
        int GetQualityLevel(int commonLevel, string quality);
        int GetAddLevel();
    }
}

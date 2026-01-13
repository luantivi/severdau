using System.Collections.Generic;
using ScriptInterfaces;

namespace ScriptWrapper
{
    public class TowerManager : ITowerManager
    {
        public float CaculateDungeonGrowth(int battlePower, int chapter, int chapterNodeIndex, Dictionary<int, int> qualityBuffCount, int difficulty)
        {
            float param = 0f;
            int ppower = 140000;

            int low, midium, high;
            qualityBuffCount.TryGetValue(1, out low);
            qualityBuffCount.TryGetValue(2, out midium);
            qualityBuffCount.TryGetValue(3, out high);

            param = battlePower * 1f / ppower;
            param *= (1 + 0.04f * low + 0.09f * midium + 0.19f * high);

            //层数
            switch (chapter)
            {
                case 1: param *= 0.9f; break;
                case 2: param *= 1.1f; break;
                case 3: param *= 1.25f; break;
            }

            //当前层的顺序
            param *= (1 + 0.06f * chapterNodeIndex);

            //简单不成长
            param *= difficulty == 1 ? 1f : 1.2f;

            return param;
        }

        public float CaculateIslandChallengeDungeonGrowth(int battlePower, int chapter, int node, int difficulty)
        {
            float param = 1f;
            int ppower = 140000;
            param = battlePower * 1f / ppower;

            //层数
            switch (chapter)
            {
                case 1: param *= 1.2f; break;
                case 2: param *= 1.3f; break;
                case 3: param *= 1.5f; break;
            }

            //当前层的顺序
            param *= (1 + 0.07f * (node - 4));

            //简单不成长
            param *= (1 + 0.1f * (difficulty - 2));

            return param;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EnumerateUtility
{
    public enum DailyQuestType
    {
        // 通关副本
        Dungeon = 1,
        // 对话任务
        Dialog = 2,
        // 采集任务
        Collection = 3,
        // 参与竞技场次数
        Arena = 4,
        // 使用特定物品
        UseSpecItem = 5,
        // 消耗背包物品
        UseInvenItem = 6
    }
}

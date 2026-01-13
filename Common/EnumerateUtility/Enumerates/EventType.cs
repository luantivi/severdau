using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EnumerateUtility
{
    public enum LogicCmdType
    {
        Revive = 0,
        ReviveBindPos = 1,
        ReviveDone = 2,
        BackToEquip = 3,
        /// <summary>
        /// 禁止召唤
        /// </summary>
        LockSummon = 4,
        /// <summary>
        /// 解锁召唤
        /// </summary>
        UnlockSummon = 5,

        /// <summary>
        /// 冰冻开始
        /// </summary>
        FrozenStart = 6,
        /// <summary>
        /// 冰冻结束
        /// </summary>
        FrozenEnd = 7,
        /// <summary>
        /// 昏睡开始
        /// </summary>
        SleepStart = 8,
        /// <summary>
        /// 昏睡结束
        /// </summary>
        SleepEnd = 9,
        /// <summary>
        /// 眩晕开始
        /// </summary>
        DizzyStart = 10,
        /// <summary>
        /// 眩晕结束
        /// </summary>
        DizzyEnd = 11,
        ObjectDisable = 12,
        ObjectEnable = 13,
        /// <summary>
        /// 停止移动
        /// </summary>
        MoveStop = 14,
        /// <summary>
        /// 中毒开始
        /// </summary>
        PosionStart = 15,
        /// <summary>
        /// 中毒结束
        /// </summary>
        PosionEnd = 16,
        /// <summary>
        /// 战吼开始
        /// </summary>
        WarRoarStart = 17,
        /// <summary>
        /// 战吼结束
        /// </summary>
        WarRoarEnd = 18,
        /// <summary>
        /// 出生开始
        /// </summary>
        BornStart = 19,
        /// <summary>
        /// 出生结束
        /// </summary>
        BornEnd = 20,
        /// <summary>
        /// 召唤开始
        /// </summary>
        SummonStart = 21,
        /// <summary>
        /// 召唤中
        /// </summary>
        SummonCall = 22,
        /// <summary>
        /// 召唤结束
        /// </summary>
        SummonEnd = 23,
        /// <summary>
        /// 离开战场
        /// </summary>
        LeaveBattle = 24,
        /// <summary>
        /// 死亡后幽灵形态
        /// </summary>
        DeadGhostStart = 25,
        /// <summary>
        /// 死亡后幽灵形态
        /// </summary>
        DeadGhostEnd = 26,
        /// <summary>
        /// 变身开始
        /// </summary>
        ChangeModelStart = 27,
        /// <summary>
        /// 变身结束
        /// </summary>
        ChangeModelEnd = 28,
        /// <summary>
        /// 恢复变身开始
        /// </summary>
        RestoreModelStart = 29,
        /// <summary>
        /// 恢复变身结束
        /// </summary>
        RestoreModelEnd = 30,
        /// <summary>
        /// 隐身开始
        /// </summary>
        HideStart = 31,
        /// <summary>
        /// 隐身结束
        /// </summary>
        HideEnd = 32,
        /// <summary>
        /// 重置冰山技能
        /// </summary>
        ResetAreaFrozenSkill = 33,
        /// <summary>
        /// 重置召唤门技能
        /// </summary>
        ResetSummonDoorSkill = 34,

    }
}

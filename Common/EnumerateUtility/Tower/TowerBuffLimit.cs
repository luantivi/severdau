namespace EnumerateUtility
{
    public enum TowerBuffLimit
    {
        /// <summary>
        /// 所有职业
        /// </summary>
        All = 0,
        /// <summary>
        /// 强攻系
        /// </summary>
        SingleAttack = 1,
        /// <summary>
        /// 敏攻系
        /// </summary>
        Tank = 2,
        /// <summary>
        /// 辅助系
        /// </summary>
        Support = 3,
        /// <summary>
        /// 控制系
        /// </summary>
        Control = 4,
        /// <summary>
        /// 控制系
        /// </summary>
        GroupAttack = 5,
        /// <summary>
        /// 指定hero
        /// </summary>
        Hero = 6,
        /// <summary>
        /// 所有敌方
        /// </summary>
        AllEnermy = 7
    }


    public enum TowerEventType
    {
        None = 0,
        /// <summary>
        /// 加buff
        /// </summary>
        AddBuff = 1,
        /// <summary>
        /// 加trigger
        /// </summary>
        AddTrigger = 2,
        /// <summary>
        /// 增强技能结算效果
        /// </summary>
        EnhanceSkillEffect = 3,
    }
}

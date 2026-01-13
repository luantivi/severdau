namespace CommonUtility
{
    public enum DomainTargetType
    {
        Self = 1,
        AllAlly = 2, //only Ally
        AllEnemy = 3, //only enemy
    }

    public enum DomainEventType
    {
        None = 0,          // 什么都不做
        TargetAddBuff = 1, // Target加buff
        TargetAddTrigger = 2, // Target添加触发器
        CasterAddBuff = 3, // Caster加buff
        CasterAddTrigger = 4, // Caster加触发器
        EnhanceSkillEffect = 5,
    }
}

namespace EnumerateUtility
{
    public enum SoulRingSpecType
    {
        AddNatureRatio = 1,  // 属性值百分比增加 NatureType NatureRatio
        AddNatureValue = 2,  // 属性值数值增加 NatureType NatureValue
        SkillEnergyLimit = 3, // 更改某个技能的Energy Limit SkillType ReduceValue
        EnoughSkillEnergy = 4,    // 将某个技能能量补满 SkillType
        AddBuff = 5,    // 添加某个buff
        AddTrigger = 6, // 添加某个trigger
        EnhanceSkillEffect = 7,  // 强化某个技能的某个结算效果 param1 skillId, param2 0:技能替换策略表Id
    }
}

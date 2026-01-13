using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EnumerateUtility
{
    public enum SoulBoneType
    {
        Skull = 1,
        RightHand = 2,
        RightLeg = 3,
        Body = 4,
        LeftHand = 5,
        LeftLeg = 6,
        
    }

    public enum SoulBoneNatureType
    {
        PRO_POW = 1,
        PRO_CON = 2,
        PRO_EXP = 3,
        PRO_AGI = 4,
    }

    public enum SoulBoneSpecType
    {
        AddNatureRatio = 1,  // 属性值百分比增加 NatureType NatureRatio
        AddNatureValue = 2,  // 属性值数值增加 NatureType NatureValue
        SkillEnergyLimit = 3, // 更改某个技能的Energy Limit SkillType ReduceValue
        EnoughSkillEnergy = 4,    // 将某个技能能量补满 SkillType
        AddBuff = 5,    // 添加某个buff
        AddTrigger = 6, // 添加某个trigger
        AdddNatureAddeVal = 7,//附加属性值增加 NatureType NatureValue
    }
}

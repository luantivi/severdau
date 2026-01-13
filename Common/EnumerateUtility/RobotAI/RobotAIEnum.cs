namespace EnumerateUtility
{
    // 满足某种条件
    public enum AICondition
    {
        Default = 0,
        NoHeroInHand = 1, // 手中没有誓灵
        SkillManaAllGE = 2, // 手中所有技能的费均>=n
        HeroManaAnyLE = 3, // 手中有技能的费<=n
        HeroManaAllGE = 4, // 手中所有英雄的费均>=n
        TankManaEqualN = 5, // 手中有费=n的T
        ArcherManaEqualN = 6, // 手中有费=n的射手
        WarriorManaEqualN = 7, // 手牌中有费=n的战士
        HeroManaEqualN_WithoutM = 8, // 手中有费=n且没有=m的英雄
        HeroManaEqualN_GreatEqualM = 9, // 手中有费=n且所有英雄费均>=m
        HeroInHandCountLE = 10, // 手中英雄数量<=n
        OtherSkillManaGE = 11, // 其他技能均>=n(不包含满足条件下即将释放的技能)
        TankManaLE = 12, // 手中有费<=n的T
        ArcherManaLE = 13, // 手中有费<=n的射手
        WarriorManaLE = 14, // 手中有费<=n的战士
        MyPlayerHpAnyLE = 15, // 我方任一主角血量<= 血量最大值的n% 
        MyTankCountInBattleLE = 16, // 战场中我方T数量<=n
        MyArcherCountInBattleLE = 17, // 战场中我方射手数量<=n
        MyTankHpAnyLE = 18, // 我方任一T血量<=各自血量最大值的n%
        MyTankHpAllGE = 19, // 我方T血量均>=各自血量最大值的n%
        MyArcherHpAnyLE = 20, // 我方有射手血量<=血量最大值的n%
        MyWarriorAndArcherHpAnyLE = 21, // 我方战士和射手血量任一<=各自血量最大值的n%
        MyArcherCountInBattleGE = 22, // 我方战场中射手数量>=n
        MyWarriorCountInBattleGE = 23, // 我方战场中战士数量>=n
        MyWarriorAndArcherCountInBattleGE = 24, // 我方战场中射手和战士数量>=n
        MyWarriorAndArcherCountInBattleLEYours = 25, // 我方战场中战士和射手合计数量<=敌方的战士和射手合计数量
        YourArcherCountInBattleGE = 26, // 敌方战场中射手数量>=n
        YourWarriorCountInBattleGE = 27, // 敌方战场中战士数量>=n
        YourSpecHeroInBattle = 28, // 敌方战场中存在ID为n的誓灵
        YourHeroCountInBattleGE = 29, // 敌方战场中战斗单位数量>= n
        YourAnyTankHpGE = 30, // 敌方任一T血量>=n%
        ActionKillHero = 31, // 如果行为是向敌方释放技能，且该技能会导致敌方死亡
        MyCampInPosionGE = 32, // 我方主角或誓灵处在中毒状态，且剩余时间>=n
        MyCampInFrozenGE = 33, // 我方主角或誓灵处在冰冻状态，且剩余时间>=n
        MyCampInSleepGE = 34, // 我方主角或誓灵处在睡眠状态，且剩余时间>=n
        MyCampInDizzyGE = 35, // 我方主角或誓灵处在眩晕状态，且剩余时间>=n
        MyDeadHeroCountGE = 36, // 我方死亡的誓灵>=n
        YourTankEqualN = 37, // 敌方战场中T数量为n
        YourTankHpGEAndLE = 38, // 战场中所有敌方T，最高血量>=n%，最低血量<=m%
        InSecTime = 39, // 战斗已进入加时赛
        HasArcherInHandExceptN = 40, // 手牌有指定ID为N以外的射手
        HasWarriorInHandExceptN = 41, // 手牌有指定ID为N以外的战士
        NoOtherArcherButN = 42, // 手牌中职业为战士的手牌中有且仅有一张ID为N的射手
        NoOtherWarriorButN = 43, // 手牌中职业为战士的手牌中有且仅有一张ID为N的战士
        MyHeroHpAnyGE = 44, // 战场中本方any单位血量>= n%
        YourArcherAndWarrorThanMineGE = 45, // 战场中敌方输出数量-我方输出数量>=n
        YourCampMainHeroHpAnyLE = 46, // 敌方any主角血量<=n%
        YourTankAnyNotInSleep = 47, // 敌方anyT未被催眠
        SpecIdSkillInHand = 48, // 手中有ID=n的技能
        ActionKillHeroInShield = 49, // 敌方对象血量+防护罩<=技能伤害值
        YourHeroHpAnyLE = 50, // 敌方任一单位血量<= 最高血量的n%
        MyHeroAllGE = 51, // 我方所有单位血量均>=最高血量的n%
        MyArcherAndWarriorLE = 52, // 我方输出数量<=n
        
        //边路AI补充
        MySpecHeroInBattle = 53, // 我方战场中存在ID为n的誓灵
        MyPlayerAnyAttacking = 54, // 我方任一主角正在攻击
        YourPlayerAnyAttacking = 55, // 敌方任一主角正在攻击
        MyPlayerHpAnyGE = 56, // 我方任一主角血量>= 血量最大值的n% 
        YourPlayerHpAnyLE = 57, // 敌方任一主角血量<= 血量最大值的n% 
        YourPlayerHpAnyGE = 58, // 敌方任一主角血量>= 血量最大值的n% 
        YourSpecSkillExist = 59, // 场上存在敌方释放的技能n
        YourSkillLeftTimeGE = 60, // 场上存在敌方释放的技能n且剩余时间>m
        YourSkillExistGE = 61, // 尝试存在的敌方技能>=n
        YourSkillUsed = 62, // 敌方使用过指定ID技能
        MyHeroInChaosGE = 63, // 我方混乱状态英雄人数>=n
        MyHeroInAreaFrozenGE = 64, // 我方冰山内英雄人数>=n
        MyHeroInFireGE = 65, // 我方在火焰内英雄人数>=n
        YourHeroInRegion = 66, // 敌方指定区域n有英雄存在
        MyTNotInRegion = 67, // 指定区域n不存在我方T
        MyAcherAndWarriorInRegionGE = 68, // 我方在m区域输出英雄个数>=n
        YourAcherAndWarriorInRegionGE = 69, //敌方在m区域输出英雄个数>=n 
        YourTInRegion = 70, // 敌方在区域n有T
        MyTInRegion = 71, // 我方在区域N有T
        YourHeroCountWithoutMainInBattleGE = 72, //敌方战场中誓灵数量>=n
        MyHeroInBattleTimesGE = 73, // 我方誓灵n出场次数>=m
        MyHeroNotInCurse = 74, // 我方id为n的誓灵未中诅咒
        MyHeroInShield = 75, // 我方id为n的誓灵有防护罩效果
        YourHeroCountWithoutMainInBattleLE = 76, //敌方战场中誓灵数量<=n
        MyHeroHpLE = 77, // 我方id为n的誓灵血量<=m%
        MyAttackAddHpExists = 78, // 我方存在法术吸血效果
        MyWarriorCountInBattleLE = 79, // 战场中我方战士数量<=n
    }

    // 要做某种行为
    public enum AIActionType
    { 
        Default = 0, // 无行为 直接忽略
        HoldOn = 1, // HoldOn
        GroupAddHp = 2, // 释放群加血技能
        Thunder = 3, // 释放雷电术技能
        Posion = 4, // 释放施毒技能
        Switch = 5, // 释放形态切换技能
        Clear = 6,  // 释放净化技能
        Sleep = 7, // 释放睡眠技能
        Shield = 8, // 释放防护盾技能
        FocusFire = 9, // 释放急火技能
        Frozen = 10, // 释放冰冻术技能
        Revive = 11, // 释放复活技能
        Fire = 12, // 火焰术
        CallTank = 20, // 召唤T
        CallWarrior = 21, // 召唤战士
        CallArcher = 22, // 召唤射手
        CallHero = 23, // 召唤指定ID的英雄
        SpellVamp = 24,//法术吸血术
        DiamandSkin = 25,//钻石皮肤
        Curse = 26,//诅咒对方英雄使用加费
        Chaos = 27,//混乱结界
        AOEAddAttack = 28,//范围加攻击
        Copy = 29,//复制誓灵
        DispelBag = 30,//驱散袋
        SummonGate = 31,//召传送门
        AreaFrozen = 32,//冰冻术
        Dispel = 33,//驱散术
        AddSpeed = 34, // 群加速
    }

    // 行为的目标对象
    public enum AIActionTarget
    { 
        Default = 0, // 默认 无对象
        MyPlayer = 1, // 我方主角
        MyTank = 2, // 我方T
        MyArcher = 3, // 我方射手
        MyWarrior = 4, // 我方战士
        YourPlayer = 5, // 敌方主角
        YourTank = 6, // 敌方T
        YourArcher = 7, // 敌方射手
        YourWarrior = 8, // 敌方战士
        AllMyHero = 9, // 我方所有誓灵
        AllYourHero = 10, // 敌方所有誓灵
    }

    // 目标所处状态
    public enum AITargetState
    { 
        Deault = 0, // 默认 无需检查状态
        Posion = 1, // 中毒状态
        Frozen = 2, // 冰冻状态
        Sleep = 3, // 睡眠状态
        Dizzy = 4 // 眩晕状态
    }

    // 行为目标出现多个时，筛选出一个对象的策略
    public enum AIFilterType
    { 
        Default = 0, // 无策略 第一个符合条件的即可
        Nearby = 1, // 就近原则
        HpMax = 2, // 血量最高
        HpMin = 3, // 血量最低
        AttackMax = 4, // 攻击力最高
        Area8AttackMax = 5, // 区域8攻击力最高
    }

    // 释放行为的位置
    public enum AIActionPosition
    { 
        Default = 0,
        Target = 1, // 行为直接作用在对象
        TankPosition = 2, // 通用召唤T释放位置 
        ArcherPosition = 3, // 通用召唤射手释放位置
        WarriorPosition = 4, // 通用召唤战士释放指定位置
        PlayerBack = 5, // 主角身后指定位置
        HpPosition = 6, // 根据血量计算位置
        EnemyAttackPosition = 7, // 根据敌方攻击力计算位置
        UpPos = 8, // 上边路入口
        DownPos = 9, // 下边路入口
        FarthestCallPos = 10, // 最远召唤位置
        YourMainNearby = 11, // 敌方主角旁边
        MyMainFront = 12, // 我方主角身前
        MyHeroAttack = 13, // 根据我方攻击力计算位置
        AttackingMyMain = 14, // 攻击我方主角的敌方誓灵中，攻击力最高的与我方主角位置的中点
        RandomPosition = 15, // 随机坐标点
    }

    // 延迟行为类型
    public enum DelayActionType
    { 
        DoBehaviour = 1, // 放技能
        DoSummon = 2, // 召唤英雄
    }
}

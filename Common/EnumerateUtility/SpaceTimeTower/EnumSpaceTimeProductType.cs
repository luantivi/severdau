/*************************************************
    文 件 : EnumSpaceTimeProductType.cs
    日 期 : 2022年3月28日 15:47:51
    作 者 : jinzi
    策 划 : 费腾
    说 明 : 时空塔商品类型
*************************************************/
namespace EnumerateUtility.SpaceTimeTower
{
    public enum EnumSpaceTimeProductType
    {
        SpaceTimeUplevelStar = 1, //英雄升星
        SpaceTimeInherit = 2, //神袛传承
        SpaceTimeHunDaoQi = 3, //直接下发奖励
        SpaceTimeDiscardHunDaoQi = 4, //丢弃一件魂导器
        SpaceTimeUplevelGod = 5, //提升神阶
        SpaceTimeMoreCurrencyAndHunDaoQi = 6, //大量货币和debuff魂导器
        SpaceTimeRecycleHero = 7,//回收时空魂师
    }
}
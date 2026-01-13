namespace EnumerateUtility
{
    public enum GodPathTaskState
    {
        Ready = 0,
        Opening = 1,
        Finished= 2,
    }

    public enum GodPathTaskType
    {
        /// <summary>
        /// 魂师等级
        /// </summary>
        Level = 1,
        /// <summary>
        /// 极限魂环数量
        /// </summary>
        SuperSoulRingCount = 2,
        /// <summary>
        /// 某魂环位达到极限
        /// </summary>
        PosSoulRingIsSuper = 3,
        /// <summary>
        /// 某魂环位魂环达到最高等级
        /// </summary>
        PosSoulRingMaxLevel = 4,
        /// <summary>
        /// 魂环达到最高等级数量
        /// </summary>
        SoulRingMaxLevelCount = 5,
        /// <summary>
        /// 完成猎杀魂兽次数
        /// </summary>
        HuntingDungeonCount = 6,
        /// <summary>
        /// 秘境提升层数
        /// </summary>
        SecretAreaTireUpCount = 7,

        /// <summary>
        /// 完成战斗
        /// </summary>
        AssignFight = 8,
        /// <summary>
        /// 7斗罗对弈
        /// </summary>
        SevenDouluoFight = 9,
        /// <summary>
        /// 炼体
        /// </summary>
        TarinBody = 10,
        /// <summary>
        /// 登高
        /// </summary>
        Height = 11,
        /// <summary>
        /// 拔出三叉戟
        /// </summary>
        Trident = 12,
        /// <summary>
        /// 海洋之心
        /// </summary>
        OceanHeart = 13,
        /// <summary>
        /// 穿越海洋
        /// </summary>
        AcrossOcean = 14,

    }

    /// <summary>
    /// 七斗罗牌类型
    /// </summary>
    public enum GodPathCardType
    {
        Power = 1,
        Skill = 2,
        Speed = 3,
        Super = 4,
    }

    /// <summary>
    /// 海洋之心
    /// </summary>
    public enum GodPathOceanHeartType
    {
        Open = 0,
        Repaint = 1,
    }

    /// <summary>
    /// 三叉戟
    /// </summary>
    public enum GodPathTridentType
    {
        Open = 0,
        Push = 1,
    }

    public enum GodPathTridentRandomType
    {
        No = -1,
        Fail = 0,
        Success = 1,
        Great = 2,
    }

    public enum HeightActionType
    {
        None = 0,
        DoubleNum = 1,//点数x2
    }
}

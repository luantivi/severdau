namespace CommonUtility
{
    public enum PushFigureType
    {
        None = 0,
        Dungeon = 1,//副本
        BossDungeon = 2,//boss副本
        Chat = 3,//对话
        Caricature = 4,//条漫
        Box = 5,//宝箱
        Special = 6,//特殊玩法
    }

    public enum PushFigureStatus
    {
        NotOpen = 0,
        Opening = 1,
        Finished = 2,
    }
}

using System.Collections.Generic;

namespace ServerModels
{
    public class GodPathDBInfo
    {
        public int Stage { get; set; }
        public int HeroId { get; set; }
        public int Affinity { get; set; }
        public int CurrStageState { get; set; }
        public int HuntingCount { get; set; }
        public int SecretAreaTier { get; set; }
        public bool AssignFight { get; set; }
        public int SevenFightStage { get; set; }
        public int SevenFightState { get; set; }
        public int SevenFightHP { get; set; }
        public int SevenFightWinCount { get; set; }
        public int TrainBodyHP { get; set; }
        public int TrainBodyStage { get; set; }
        public bool TrainBodyBuy { get; set; }


        /// <summary>
        /// 每日点击次数
        /// </summary>
        public int HeartDailyCount { get; set; }
        /// <summary>
        /// 购买次数
        /// </summary>
        public int HeartBuyCount { get; set; }
        /// <summary>
        /// 可用次数
        /// </summary>
        public int HeartUseCount { get; set; }
        /// <summary>
        /// 当前值
        /// </summary>
        public int HeartCurrentValue { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public int HeartState { get; set; }
        /// <summary>
        /// 翻牌奖励
        /// </summary>
        public string HeartRewards = string.Empty;


        /// <summary>
        /// 购买次数
        /// </summary>
        public int TridentBuyCount { get; set; }
        /// <summary>
        /// 可用次数
        /// </summary>
        public int TridentUseCount { get; set; }
        /// <summary>
        /// 当前值
        /// </summary>
        public int TridentCurrentValue { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public int TridentState { get; set; }
        /// <summary>
        /// 穿越海洋拼图
        /// </summary>
        public string AcroessOceanPuzzle { get; set; }
    }
}
